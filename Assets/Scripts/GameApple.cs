using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class GameApple : MonoBehaviour
{
    public Sprite winApple;
    public Sprite lostApple;
    public Sprite goElement;
    public Sprite noneElement;

    public void ChangeImage(Image clickedImage)
    {


        AppleComponent appleComp = clickedImage.GetComponent<AppleComponent>();

        appleComp.otherImages.ForEach(image =>
        {
            image.sprite = noneElement;
        } );


        if (clickedImage != null && winApple != null)
        {


            clickedImage.sprite = winApple;

        }
    }

}
