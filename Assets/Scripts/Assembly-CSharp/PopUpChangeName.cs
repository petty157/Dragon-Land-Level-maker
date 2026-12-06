using SocialPoint.Attributes;
using SocialPoint.Base;
using UnityEngine;

public class PopUpChangeName : ViewController
{
	public delegate void ChangeName();

	private const string KeyResponse = "response";

	private const string KeySuccess = "success";

	public UISprite back;

	public UILabel dragonNameLabel;

	public UIInput input;

	public UISprite closeButton;

	public GameObject spinner;

	public event ChangeName ChangeNameEvent;

	public static PopUpChangeName Create()
	{
		GameObject original = Resources.Load("Popups/PopUpChangeName") as GameObject;
		GameObject gameObject = Object.Instantiate(original);
		PopUpChangeName component = gameObject.GetComponent<PopUpChangeName>();
		component.Init();
		return component;
	}

	public override void Init()
	{
		base.Init();
		spinner.SetActive(false);
		SetDefaultName();
	}

	public void SetDefaultName()
	{
		input.defaultText = UserState.Instance.UserName;
		input.value = UserState.Instance.UserName;
	}

	private void OnSetUserNameResponse(Error err, AttrDic dic)
	{
		if (!(this == null))
		{
			dic = dic["response"].AsDic;
			if (dic.ContainsKey("success"))
			{
				bool available = dic["success"].AsValue.ToBool();
				HandleResponse(available);
			}
		}
	}

	private void HandleResponse(bool available)
	{
		if (available)
		{
			UserState.Instance.UserName = UserState.Instance.temporalUserName;
			if (this.ChangeNameEvent != null)
			{
				this.ChangeNameEvent();
			}
			spinner.SetActive(false);
			input.defaultText = input.value;
			input.value = null;
			input.RemoveFocus();
			OnClose();
		}
	}

	public void OnSubmitName()
	{
		if (input.value == string.Empty)
		{
			input.value = null;
			input.RemoveFocus();
		}
		else
		{
			UserState.Instance.temporalUserName = input.value;
			spinner.SetActive(true);
			CommandHelper.SendSetUserNameCommand(UserState.Instance.temporalUserName, OnSetUserNameResponse);
		}
	}

	public void DoSubmitName(string name)
	{
		input.value = name;
		OnSubmitName();
	}
}
