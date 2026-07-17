using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class LoadingManager : MonoBehaviour
{
    public Slider loadingBar;

    private IEnumerator Start()
    {
        loadingBar.value = 0;

        while (loadingBar.value < 1)
        {
            loadingBar.value += Time.deltaTime / 2f;
            yield return null;
        }

        SceneManager.LoadScene("CityScene");
    }
}