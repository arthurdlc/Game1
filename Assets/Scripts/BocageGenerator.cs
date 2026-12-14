using UnityEngine;

public class BocageGenerator : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private int seed;
    private System.Random rng;
    private void ChoisirSeed()
    {
        // 1. On lit la seed créée par le menu
        seed = GameData.Seed;

        // 2. Si elle vaut 0 (scène lancée sans passer par le menu), on en crée une
        if (seed == 0)
        {
            GameData.NouvelleSeed();   // crée la seed et la range dans GameData.Seed
            seed = GameData.Seed;      // on la relit
        }

        // 3. On crée le générateur avec cette seed
        rng = new System.Random(seed);

        // 4. On affiche la seed utilisée
        Debug.Log("Seed utilisée = " + seed);
    }
    void Start()
    {
        ChoisirSeed();
    }

    void Update()
    {
        
    }
}
