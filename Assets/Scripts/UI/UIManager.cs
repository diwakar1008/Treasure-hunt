using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] private PlayerData playerData;

    [SerializeField] private TMP_Text playerName;



    private void Start()
    {
        LoadData();
    }

    public void LoadData()
    {
        playerName.text = playerData.playerName;
    }

}
