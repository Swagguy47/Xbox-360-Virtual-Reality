using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using UnityEngine.Events;

public class UI_ConfigButton : MonoBehaviour {

	[SerializeField] Image _icon;
	[SerializeField] Text _label;
	public VR_UiInteractable _interactable;
	[HideInInspector] public string _description;

	public void SetupButton(string text, Sprite icon, string description){
		_icon.sprite = icon;
		_label.text = text;
		_interactable.descriptionText = text;
		_description = description;
	}
}
