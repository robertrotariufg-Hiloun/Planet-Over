using UnityEngine;
using UnityEngine.UI;

public class CraftingManager : MonoBehaviour
{
    public LevelManager levelManager;
    public PlayerController player;
    public GameObject propulsoresText;
    public GameObject errorText;

    [SerializeField]
    private AudioClip succes;
    [SerializeField]
    private AudioClip error;

    void Start()
    {
        player = FindObjectOfType<PlayerController>();

        if (GameManager.Instance != null && GameManager.Instance.PropulsoresCrafteados && propulsoresText != null)
        {
            propulsoresText.SetActive(true);
        }
    }

    public bool Craft(Receta receta)
    {
        if (TieneRecursos(receta) == false)
        {
            Sonar(error);
            errorText.SetActive(true);
            return false;
        }

        Sonar(succes);
        RestarRecursos(receta);

        switch (receta.tipo)
        {
            case TipoCrafteo.MejoraArma:
                player.baseDamage += receta.damageBonus;
                player.damage = player.baseDamage;
                levelManager.armaActual = receta;
                break;

            case TipoCrafteo.MejoraArmadura:
                levelManager.armaduraActual = receta;
                break;

            case TipoCrafteo.Curacion:
                levelManager.AddRecetaInventario(receta);
                break;

            case TipoCrafteo.VidaMaxima:
                player.maxLife += receta.lifeBonus;
                player.UpdateLife();
                break;

            case TipoCrafteo.Propulsores:
                if (propulsoresText != null)
                {
                    propulsoresText.SetActive(true);
                }
                break;
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.SaveCraft(receta);
        }

        levelManager.ActualizarStats();
        errorText.SetActive(false);
        return true;
    }

    private void Sonar(AudioClip clip)
    {
        if (clip == null || AudioManager.instance == null) return;
        AudioManager.instance.PlayUISFX(clip);
    }

    private bool TieneRecursos(Receta receta)
    {
        return levelManager.GetCantidad(TipoRecurso.PlantaRoja) >= receta.redPlant
            && levelManager.GetCantidad(TipoRecurso.PlantaAzul) >= receta.bluePlant
            && levelManager.GetCantidad(TipoRecurso.FragmentoMetal) >= receta.metal
            && levelManager.GetCantidad(TipoRecurso.Piedra) >= receta.stone
            && levelManager.GetCantidad(TipoRecurso.Fluorita) >= receta.fluorita
            && levelManager.GetCantidad(TipoRecurso.Mineral) >= receta.sugilita;
    }

    private void RestarRecursos(Receta receta)
    {
        levelManager.ConsumeItem(TipoRecurso.PlantaRoja, receta.redPlant);
        levelManager.ConsumeItem(TipoRecurso.PlantaAzul, receta.bluePlant);
        levelManager.ConsumeItem(TipoRecurso.FragmentoMetal, receta.metal);
        levelManager.ConsumeItem(TipoRecurso.Piedra, receta.stone);
        levelManager.ConsumeItem(TipoRecurso.Fluorita, receta.fluorita);
        levelManager.ConsumeItem(TipoRecurso.Mineral, receta.sugilita);
    }
}
