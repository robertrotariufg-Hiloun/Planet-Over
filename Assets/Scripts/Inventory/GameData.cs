using System;
using System.Collections.Generic;
using UnityEngine;

public enum TipoRecurso
{
    PlantaRoja,
    FragmentoMetal,
    Piedra,
    PlantaAzul,
    Fluorita,
    Sugilita,
    Comida,
    
    Pocion
}

[Serializable]
public class Recursos
{
    public TipoRecurso tipo;
    public int cantidad;
    public Sprite imageObj;
}

[Serializable]
public class GameData
{
    [Header("Crafteos")]
    public List<Receta> inventarioUsuario;
    [Header("Recursos")]
    public Recursos[] recursos;
}
