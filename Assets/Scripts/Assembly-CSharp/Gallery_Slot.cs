using UnityEngine;
using UnityEngine.UI;

public class Gallery_Slot : MonoBehaviour
{
	public Text filename;

	public Text seed;

	public Text score;

	public Text mode;

	public Image background;

	public Button interactive;

	public Text loadingText;

	[Header("Don't Assign")]
	public bool used;

	public recording_class rc;

	public bool is_set_seed;

	public int seed_value;
}
