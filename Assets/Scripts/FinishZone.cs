using UnityEngine;
using UnityEngine.SceneManagement;

public class FinishZone : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Уровень пройден!");
            // SceneManager.LoadScene("NextLevel"); // раскомментируй для загрузки
        }
    }
}
