using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement; // make sure this is included

public class NextLevel : MonoBehaviour
{
    public string nextLevelName; // set this in the Inspector for each level

    public void LoadNextLevel()
    {
        // Load the level specified in the Inspector
        SceneManager.LoadScene(nextLevelName);

        // Make sure timeScale is normal
        Time.timeScale = 1.0f;
    }
}