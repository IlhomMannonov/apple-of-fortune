using UnityEngine;
using TMPro;
public class Click : MonoBehaviour
{


    public int count = 0;
    public TMP_Text countText;
    void Start()
    {
        countText.text = "0";
    }

}
