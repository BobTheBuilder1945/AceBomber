using UnityEngine;

public class MusicHandler : MonoBehaviour
{
    [Header("Referenes")]
    [SerializeField] private PauseMenuHandler pauseMenuHandler;
    [SerializeField] private AudioSource audioSource;

    void Update()
    {
        if(pauseMenuHandler.isPaused || EndGameScreenHandler.isGameOver 
        || TutorialHandler.isTutorialActive) audioSource.Pause();
        
        else if(!audioSource.isPlaying) audioSource.UnPause();
    }
}
