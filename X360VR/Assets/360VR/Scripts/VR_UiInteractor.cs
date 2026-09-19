using UnityEngine;
using System.Collections;

public class VR_UiInteractor : MonoBehaviour {
	
	[SerializeField] TextMesh descriptionLabel;
	[SerializeField] VR_InteractionLaser laser;
	[SerializeField] LayerMask interactableLayers;

	bool active;

	VR_UiInteractable currentInteractable;
	Collider currentCollider;

	void Start(){
		//SetActive (true);
	}

	void Update(){

		if (!active)
			return;

		RaycastHit hit;
		if (Physics.Raycast (transform.position, transform.TransformDirection (Vector3.forward), out hit, 100, interactableLayers)) {
			if (hit.collider.tag != "Interactable")
				return;

			if (hit.collider == currentCollider) {
				
				laser.SetTarget(hit.point, Quaternion.identity);
				return;
			}

			var button = hit.collider.gameObject.GetComponent<VR_UiInteractable>(); 

			if (currentInteractable != null)
				currentInteractable.SetHovered(false);
			
			currentInteractable = button;
			currentCollider = hit.collider;
			descriptionLabel.text = currentInteractable.descriptionText;

			var rot = currentCollider.transform.rotation.eulerAngles;
			rot.y += 180;

			laser.SetTarget(hit.point, Quaternion.Euler(rot));
			
		} else {
			if (currentInteractable != null)
				currentInteractable.SetHovered(false);
			
			currentInteractable = null;
			currentCollider = null;
			laser.SetTarget(Vector3.zero, Quaternion.identity);
			descriptionLabel.text = string.Empty;
		}

		if (currentInteractable != null)
			currentInteractable.SetHovered(true);
	}

	//	TODO: this needs to be set to listen to a VR input later
	public void Select(){
		if (currentInteractable != null)
			currentInteractable.Select();
	}

	public void SetActive(bool isActive){
		active = isActive;
		laser.SetVisible(isActive);
	}
}
