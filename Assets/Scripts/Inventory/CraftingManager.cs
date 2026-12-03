using UnityEngine;
using UnityEngine.UI;

public class CraftingManager : MonoBehaviour
{
    public LevelManager levelManager;
    public PlayerController player;
    public GameObject errorText;

    [SerializeField]
    private AudioClip succes;
    [SerializeField]
    private AudioClip error;

    public bool Craft(Receta receta)
    {
        if (TieneRecursos(receta) == false)
        {
            //AudioManager.Instance.PlaySFX(error);
            errorText.SetActive(true);
            return false;
        }

        //AudioManager.Instance.PlaySFX(succes);
        RestarRecursos(receta);

        switch (receta.tipo)
        {
            case TipoCrafteo.MejoraArma:
                player.baseDamage += receta.damageBonus;
                player.damage = player.baseDamage;
                //player.UpdateDamage();
                levelManager.armaActual = receta;
                break;

            case TipoCrafteo.MejoraArmadura:
                //player.armadura += receta.armorBonus;
                levelManager.armaduraActual = receta;
                break;

            case TipoCrafteo.Curacion:
                //player.HealLife(receta.lifeBonus);
                break;

            case TipoCrafteo.VidaMaxima:
                player.maxLife += receta.lifeBonus;
                player.UpdateLife();
                break;
        }

        levelManager.ActualizarStats();
        errorText.SetActive(false);
        return true;
    }

    //REVISAR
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
        levelManager.AddItem(TipoRecurso.PlantaRoja, -receta.redPlant);
        levelManager.AddItem(TipoRecurso.PlantaAzul, -receta.bluePlant);
        levelManager.AddItem(TipoRecurso.FragmentoMetal, -receta.metal);
        levelManager.AddItem(TipoRecurso.Piedra, -receta.stone);
        levelManager.AddItem(TipoRecurso.Fluorita, -receta.fluorita);
        levelManager.AddItem(TipoRecurso.Mineral, -receta.sugilita);
    }
}