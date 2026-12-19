using UnityEngine;

public enum TipoCrafteo
{
    MejoraArma,
    MejoraArmadura,
    Curacion,
    VidaMaxima,
    Propulsores
}

[CreateAssetMenu(fileName = "Receta", menuName = "Crafting/Receta")]

public class Receta : ScriptableObject
{
    [Header("Tipo")]
    public TipoCrafteo tipo;

    [Header("Stats")]
    public float damageBonus;   // MejoraArma: daño que suma
    public float armorBonus;    // MejoraArmadura: armadura que suma
    public float lifeBonus;     // Curacion: vida que cura | VidaMaxima: vida máxima que suma

    [Header("Description")]
    public Sprite objectImage;
    public string itemName;
    public string description;
    public string LVL;

    [Header("Costs")]
    public int redPlant;
    public int bluePlant;
    public int metal;
    public int stone;
    public int fluorita;
    public int sugilita;

    [Header("Siguiente nivel")]
    public Receta siguienteNivel;
}
