using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class VR_UiInteractable : MonoBehaviour {
	[SerializeField] Button button;

	[Tooltip("Optional")]
	[SerializeField] Animator hoverAnim;

	public string descriptionText;

	public void SetHovered(bool hover){
		if (hoverAnim != null)
			hoverAnim.SetBool ("hovered", hover);
	}

	public void Select(){
		button.onClick.Invoke();
	}
}
