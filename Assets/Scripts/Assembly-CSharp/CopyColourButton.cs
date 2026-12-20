using UnityEngine;

public class CopyColourButton : MonoBehaviour
{
    public SkinManager skin;
    public int copy;   // the target that gets copied
    public int index;  // the target that receives the color

    public void Click()
    {
        skin.copyColor(copy, index);
    }
}