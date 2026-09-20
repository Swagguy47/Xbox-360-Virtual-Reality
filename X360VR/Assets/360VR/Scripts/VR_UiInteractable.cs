using UnityEngine;
using System.Collections;
using UnityEngine.Events;

public class VR_UiInteractable : MonoBehaviour {
	[SerializeField] UnityEvent onSelected;

	[Tooltip("Optional")]
	[SerializeField] Animator hoverAnim;

	public string descriptionText;

	public void SetHovered(bool hover){
		if (hoverAnim != null)
			hoverAnim.SetBool ("hovered", hover);
	}

	public void Select(){
		onSelected.Invoke();
		if (hoverAnim != null)
			hoverAnim.SetTrigger ("selected");
	}
}
