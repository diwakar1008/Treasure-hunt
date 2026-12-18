using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;
    [SerializeField] private PlayerData playerData;

    [SerializeField] private TMP_Text playerName;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        LoadData();
    }

    public void LoadData()
    {
        playerName.text = playerData.playerName;
    }




    public void Play()
    {
        SceneManager.LoadScene("Game");
    }

}
