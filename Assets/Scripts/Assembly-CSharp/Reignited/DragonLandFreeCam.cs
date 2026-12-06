using UnityEngine;

/// <summary>Free fly camera for Dragon Land Reignited (toggle with F key).</summary>
public static class DragonLandFreeCam
{
    const float MoveSpeed = 15f;
    const float FastMultiplier = 3f;
    const float RotateSpeed = 90f;

    static bool _active;
    static int _lastToggleFrame = -1;
    static Vector3 _savedPos;
    static Vector3 _savedEuler;
    static bool _savedCameraFree;
    static bool _savedCamThirdPerson;
    static bool _savedSecondCam;
    static bool _savedOrientative;
    static bool _savedFixedOrientation;
    static bool _savedIgnoreInput;
    static bool _guiSceneWasActive;
    static bool _guiGoalsWasActive;
    static bool _guiManagerWasActive;
    static bool _ifaceIphoneWasActive;
    static bool _ifaceIpadWasActive;
    static Camera _targetCam;

    public static bool IsActive
    {
        get { return _active; }
    }

    public static Camera GetActiveCamera()
    {
        if (Camera.main != null) return Camera.main;
        var third = Object.FindObjectOfType<CameraThirdPerson>();
        if (third != null) return third.GetComponent<Camera>();
        foreach (var c in Camera.allCameras)
        {
            if (c != null && c.enabled && !c.name.Contains("UICamera") && !c.name.Contains("UI Camera"))
                return c;
        }
        return Camera.current ?? Object.FindObjectOfType<Camera>();
    }

    public static void Tick()
    {
        Camera cam = GetActiveCamera();
        if (cam == null)
        {
            if (_active) Exit();
            return;
        }

        if (Input.GetKeyUp(KeyCode.F) && Time.frameCount != _lastToggleFrame)
        {
            _lastToggleFrame = Time.frameCount;
            if (_active)
                Exit();
            else
                Enter(cam);
        }

        if (!_active)
            return;

        EnforceHiddenUi();
        UpdateCamera();
    }

    static void Enter(Camera cam)
    {
        if (cam == null) return;
        _targetCam = cam;

        _active = true;
        _savedPos = cam.transform.position;
        _savedEuler = cam.transform.eulerAngles;

        var igc = IGameController.IGCInstance;
        if (igc != null)
        {
            _savedCameraFree = igc.CameraFree;
            igc.CameraFree = true;
        }

        var third = cam.GetComponent<CameraThirdPerson>();
        if (third != null)
        {
            _savedCamThirdPerson = third.enabled;
            third.enabled = false;
        }

        var second = cam.GetComponent<SecondCameraThirdPerson>();
        if (second != null)
        {
            _savedSecondCam = second.enabled;
            second.enabled = false;
        }

        var orient = cam.GetComponent<CameraOrientativeTrigger>();
        if (orient != null)
        {
            _savedOrientative = orient.enabled;
            orient.enabled = false;
        }

        var fixedOrient = cam.GetComponent<CameraFixedOrientation>();
        if (fixedOrient != null)
        {
            _savedFixedOrientation = fixedOrient.enabled;
            fixedOrient.enabled = false;
        }

        _savedIgnoreInput = false;
        if (igc != null && igc.PlayerControllerProxyRef != null && igc.PlayerControllerProxyRef.IsValidDragon())
        {
            var input = igc.PlayerControllerProxyRef.GetDragon().GetInputController();
            if (input != null)
            {
                _savedIgnoreInput = input.IgnoreInput;
                input.IgnoreInput = true;
            }
        }

        SaveUiState();
        HideAllUi();
        Debug.Log("[DragonLandFreeCam] ACTIVE - Controls: WASD/ZQSD to fly, Space/E up, Ctrl/C down, Mouse/Arrows to look, Shift for fast speed, F to exit.");
    }

    static void Exit()
    {
        if (!_active)
            return;

        _active = false;

        var cam = _targetCam ?? GetActiveCamera();
        if (cam != null)
        {
            cam.transform.position = _savedPos;
            cam.transform.eulerAngles = _savedEuler;

            var third = cam.GetComponent<CameraThirdPerson>();
            if (third != null)
                third.enabled = _savedCamThirdPerson;

            var second = cam.GetComponent<SecondCameraThirdPerson>();
            if (second != null)
                second.enabled = _savedSecondCam;

            var orient = cam.GetComponent<CameraOrientativeTrigger>();
            if (orient != null)
                orient.enabled = _savedOrientative;

            var fixedOrient = cam.GetComponent<CameraFixedOrientation>();
            if (fixedOrient != null)
                fixedOrient.enabled = _savedFixedOrientation;
        }

        var igc = IGameController.IGCInstance;
        if (igc != null)
        {
            igc.CameraFree = _savedCameraFree;
            if (igc.PlayerControllerProxyRef != null && igc.PlayerControllerProxyRef.IsValidDragon())
            {
                var input = igc.PlayerControllerProxyRef.GetDragon().GetInputController();
                if (input != null)
                    input.IgnoreInput = _savedIgnoreInput;
            }
        }

        RestoreUiState();
        _targetCam = null;
        Debug.Log("[DragonLandFreeCam] DEACTIVATED");
    }

    static void SaveUiState()
    {
        _guiSceneWasActive = false;
        _guiGoalsWasActive = false;
        _guiManagerWasActive = false;
        _ifaceIphoneWasActive = false;
        _ifaceIpadWasActive = false;

        var gc = GameController.instance;
        if (gc == null || gc.GUISceneController == null)
            return;

        var ui = gc.GUISceneController;
        if (ui.GUIScene != null)
            _guiSceneWasActive = ui.GUIScene.gameObject.activeSelf;
        if (ui.GUIGoals != null)
            _guiGoalsWasActive = ui.GUIGoals.gameObject.activeSelf;
        if (ui.GUIManager != null)
            _guiManagerWasActive = ui.GUIManager.gameObject.activeSelf;

        var joy = igcJoystick();
        if (joy != null)
        {
            if (joy.InterfaceIPHONE != null)
                _ifaceIphoneWasActive = joy.InterfaceIPHONE.gameObject.activeSelf;
            if (joy.InterfaceIPAD != null)
                _ifaceIpadWasActive = joy.InterfaceIPAD.gameObject.activeSelf;
        }
    }

    static void HideAllUi()
    {
        var gc = GameController.instance;
        if (gc == null)
            return;

        gc.ActivateJoystick(false);
        if (gc.GUISceneController != null)
        {
            var ui = gc.GUISceneController;
            if (ui.GUIScene != null)
                ui.GUIScene.gameObject.SetActive(false);
            if (ui.GUIGoals != null)
                ui.GUIGoals.gameObject.SetActive(false);
            if (ui.GUIManager != null)
                ui.GUIManager.gameObject.SetActive(false);
        }

        var joy = igcJoystick();
        if (joy != null)
        {
            joy.DeactivateCurrentJoystick(false);
            if (joy.InterfaceIPHONE != null)
                joy.InterfaceIPHONE.gameObject.SetActive(false);
            if (joy.InterfaceIPAD != null)
                joy.InterfaceIPAD.gameObject.SetActive(false);
        }
    }

    static void EnforceHiddenUi()
    {
        HideAllUi();
    }

    static void RestoreUiState()
    {
        var gc = GameController.instance;
        if (gc == null || gc.GUISceneController == null)
            return;

        var ui = gc.GUISceneController;
        if (ui.GUIManager != null)
            ui.GUIManager.gameObject.SetActive(_guiManagerWasActive);
        if (ui.GUIGoals != null)
            ui.GUIGoals.gameObject.SetActive(_guiGoalsWasActive);
        if (ui.GUIScene != null)
            ui.GUIScene.gameObject.SetActive(_guiSceneWasActive);

        var joy = igcJoystick();
        if (joy != null)
        {
            if (joy.InterfaceIPHONE != null)
                joy.InterfaceIPHONE.gameObject.SetActive(_ifaceIphoneWasActive);
            if (joy.InterfaceIPAD != null)
                joy.InterfaceIPAD.gameObject.SetActive(_ifaceIpadWasActive);
        }

        if (_guiSceneWasActive)
            gc.ActivateJoystick(true);
    }

    static JoystickController igcJoystick()
    {
        var igc = IGameController.IGCInstance;
        if (igc == null)
            return null;
        return igc.JoystickControllerRef;
    }

    static void UpdateCamera()
    {
        var cam = _targetCam ?? GetActiveCamera();
        if (cam == null)
            return;

        var t = cam.transform;
        var speed = MoveSpeed * (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift) ? FastMultiplier : 1f);
        var dt = Time.deltaTime;

        var move = Vector3.zero;
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.Z))
            move += t.forward;
        if (Input.GetKey(KeyCode.S))
            move -= t.forward;
        if (Input.GetKey(KeyCode.D))
            move += t.right;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.Q))
            move -= t.right;
        if (Input.GetKey(KeyCode.E) || Input.GetKey(KeyCode.Space))
            move += Vector3.up;
        if (Input.GetKey(KeyCode.C) || Input.GetKey(KeyCode.LeftControl))
            move -= Vector3.up;

        if (move.sqrMagnitude > 0.0001f)
            t.position += move.normalized * speed * dt;

        var yaw = 0f;
        var pitch = 0f;
        if (Input.GetKey(KeyCode.LeftArrow))
            yaw -= RotateSpeed * dt;
        if (Input.GetKey(KeyCode.RightArrow))
            yaw += RotateSpeed * dt;
        if (Input.GetKey(KeyCode.UpArrow))
            pitch -= RotateSpeed * dt;
        if (Input.GetKey(KeyCode.DownArrow))
            pitch += RotateSpeed * dt;

        if (Input.GetMouseButton(1))
        {
            yaw += Input.GetAxis("Mouse X") * RotateSpeed * 1.5f * dt;
            pitch -= Input.GetAxis("Mouse Y") * RotateSpeed * 1.5f * dt;
        }

        if (Mathf.Abs(yaw) > 0.001f)
            t.Rotate(Vector3.up, yaw, Space.World);
        if (Mathf.Abs(pitch) > 0.001f)
            t.Rotate(Vector3.right, pitch, Space.Self);
    }
}
