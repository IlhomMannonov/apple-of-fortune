using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class GameManager : MonoBehaviour
{
    public double balance = 100000;
    public double betAmount = 3000;
    public double minBet = 3000;
    public double maxBet = 10000000;
    private string GAME_STATUS = "WAIT";

    private string VALYUTA = " сум";
    public TMP_Text betAmountText;
    public TMP_Text balanceText;
    void Start()
    {
        balance = 1000000;
        betAmountText.text = minBet.ToString() + VALYUTA;
        balanceText.text = balance.ToString() + VALYUTA;


    }

    void Update()
    {
        
    }


    public string getGameStatus()
    {
        return this.GAME_STATUS;
    }
    public void setGameStatus(string status)
    {
        this.GAME_STATUS = status;
    }
}
