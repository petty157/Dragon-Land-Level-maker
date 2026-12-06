using System;
using UnityEngine;

public enum DL_KeyboardLayoutType
{
    Auto = 0,
    QWERTY = 1,
    AZERTY = 2,
    QWERTZ = 3
}

public static class DL_KeyboardLayout
{
    private const string PrefKeyLayout = "DL_KeyboardLayoutType";

    public static void Initialize()
    {
    }

    public static DL_KeyboardLayoutType GetActiveLayout()
    {
        DL_KeyboardLayoutType layout = (DL_KeyboardLayoutType)PlayerPrefs.GetInt(PrefKeyLayout, (int)DL_KeyboardLayoutType.Auto);
        if (layout == DL_KeyboardLayoutType.Auto)
        {
            if (Application.systemLanguage == SystemLanguage.French)
            {
                return DL_KeyboardLayoutType.AZERTY;
            }
            return DL_KeyboardLayoutType.QWERTY;
        }
        return layout;
    }

    public static void SetActiveLayout(DL_KeyboardLayoutType layout)
    {
        PlayerPrefs.SetInt(PrefKeyLayout, (int)layout);
        PlayerPrefs.Save();
    }

    public static bool IsForwardPressed()
    {
        int customUp = PlayerPrefs.GetInt("Apk03Key_Up", -1);
        if (customUp > 0 && Input.GetKey((KeyCode)customUp)) return true;

        DL_KeyboardLayoutType layout = GetActiveLayout();
        if (layout == DL_KeyboardLayoutType.AZERTY)
        {
            return Input.GetKey(KeyCode.Z) || Input.GetKey(KeyCode.UpArrow);
        }
        return Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow);
    }

    public static bool IsBackwardPressed()
    {
        int customDown = PlayerPrefs.GetInt("Apk03Key_Down", -1);
        if (customDown > 0 && Input.GetKey((KeyCode)customDown)) return true;
        return Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow);
    }

    public static bool IsLeftPressed()
    {
        int customLeft = PlayerPrefs.GetInt("Apk03Key_Left", -1);
        if (customLeft > 0 && Input.GetKey((KeyCode)customLeft)) return true;

        DL_KeyboardLayoutType layout = GetActiveLayout();
        if (layout == DL_KeyboardLayoutType.AZERTY)
        {
            return Input.GetKey(KeyCode.Q) || Input.GetKey(KeyCode.LeftArrow);
        }
        return Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow);
    }

    public static bool IsRightPressed()
    {
        int customRight = PlayerPrefs.GetInt("Apk03Key_Right", -1);
        if (customRight > 0 && Input.GetKey((KeyCode)customRight)) return true;
        return Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow);
    }

    public static bool IsJumpPressed()
    {
        int jumpKey = PlayerPrefs.GetInt("Apk03Key_Jump", (int)KeyCode.Space);
        return Input.GetKey((KeyCode)jumpKey) || Input.GetKey(KeyCode.Space);
    }

    public static bool IsJumpJustPressed()
    {
        int jumpKey = PlayerPrefs.GetInt("Apk03Key_Jump", (int)KeyCode.Space);
        return Input.GetKeyDown((KeyCode)jumpKey) || Input.GetKeyDown(KeyCode.Space);
    }

    public static bool IsSpecialPressed()
    {
        int boostKey = PlayerPrefs.GetInt("Apk03Key_Boost", (int)KeyCode.LeftShift);
        return Input.GetKey((KeyCode)boostKey) || Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
    }

    public static bool IsSpecialJustPressed()
    {
        int boostKey = PlayerPrefs.GetInt("Apk03Key_Boost", (int)KeyCode.LeftShift);
        return Input.GetKeyDown((KeyCode)boostKey) || Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.RightShift);
    }

    public static bool IsAttackPressed()
    {
        int attackKey = PlayerPrefs.GetInt("Apk03Key_Attack", (int)KeyCode.E);
        return Input.GetKey((KeyCode)attackKey) || Input.GetKey(KeyCode.E) || Input.GetKey(KeyCode.LeftControl);
    }

    public static bool IsAttackJustPressed()
    {
        int attackKey = PlayerPrefs.GetInt("Apk03Key_Attack", (int)KeyCode.E);
        return Input.GetKeyDown((KeyCode)attackKey) || Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.LeftControl);
    }

    public static Vector2 GetMovementVector()
    {
        Vector2 v = Vector2.zero;
        if (IsForwardPressed()) v.y += 1f;
        if (IsBackwardPressed()) v.y -= 1f;
        if (IsRightPressed()) v.x += 1f;
        if (IsLeftPressed()) v.x -= 1f;

        if (v.sqrMagnitude > 1f)
        {
            v.Normalize();
        }
        return v;
    }
}

