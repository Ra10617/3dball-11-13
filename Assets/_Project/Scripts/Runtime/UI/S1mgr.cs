using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class S1Mgr : MonoBehaviour
{
    public Button btnMain;
    public Button btnRestart;

    void Start()
    {
        if (btnMain != null)
        {
            btnMain.onClick.AddListener(OnMainClick);
        }

        if (btnRestart != null)
        {
            btnRestart.onClick.AddListener(OnRestartClick);
        }
    }

    private void OnMainClick()
    {
        SceneManager.LoadScene("S0");
    }

    private void OnRestartClick()
    {
        SceneManager.LoadScene("S1");
    }
}
