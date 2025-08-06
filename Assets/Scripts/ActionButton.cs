using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class ActionButton : MonoBehaviour
{
  
    public Button minButton;
    public Button x2Button;
    public Button xl2Button;
    public Button maxButton;
    

    public GameManager gameManager;
    public Canvas modalCanvas;
    void Start()
    {
     if (gameManager.getGameStatus() == "WAIT")
        {
            disableButton(minButton);
            disableButton(x2Button);
            disableButton(xl2Button);
            disableButton(maxButton);
        }  
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    public void ClickPlay()
    {
        if (gameManager.balance <= 0)
        {
            modalCanvas.gameObject.SetActive(true);
        }
        print("suka bla");
    }

    private void disableButton(Button button)
    {

        button.interactable = false;
        TMP_Text text = button.GetComponentInChildren<TMP_Text>();
        Color c = text.color;
        c.a = 0.2f;
        text.color = c;
    }
    private void activateButton(Button button)
    {

        button.interactable = true;
        TMP_Text text = button.GetComponentInChildren<TMP_Text>();
        Color c = text.color;
        c.a = 1f;
        text.color = c;
    }
    public void closeAlertModal()
    {
        modalCanvas.gameObject.SetActive(false);
    }
}
