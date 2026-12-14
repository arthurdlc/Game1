using UnityEngine;
using UnityEngine.SceneManagement; // pour changer de scène

public class MainMenuScript : MonoBehaviour
{
    // ===== 1. LES VARIABLES =====
    // Ici tu mettras les références dont tu as besoin
    // (par exemple les panneaux Options et Contrôles)


    // ===== 2. LES FONCTIONS DES BOUTONS =====

    public void NewGame()
    {
        GameData.NouvelleSeed();
        SceneManager.LoadScene("Game");
    }

    public void LoadGame()
    {
        // charger une sauvegarde (on verra plus tard)
    }

    public void OpenOptions()
    {
        // afficher le menu des options
    }

    public void OpenControls()
    {
        // afficher les contrôles
    }
}   