using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class UI_ConfigPanel : MonoBehaviour {

	[SerializeField] Text description;

	//[Serializable]
	public struct Page{
		public string text, description;
		public Sprite icon;
		public ElementType type;
		public int value;
	}

	public enum ElementType{
		Button,
		Subpage,
		Float,
		Enum
	}
}
