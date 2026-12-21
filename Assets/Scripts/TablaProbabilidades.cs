using UnityEngine;

public static class TablaProbabilidades
{
    public static TipoRecurso TipoAlPicarPiedra()
    {
        float r = Random.Range(0f, 100f);

        if (r < 75f) return TipoRecurso.Piedra;
        if (r < 85f) return TipoRecurso.Fluorita;
        if (r < 95f) return TipoRecurso.Sugilita;
        return TipoRecurso.FragmentoMetal;
    }

    public static int Cantidad(TipoRecurso tipo)
    {
        float r = Random.Range(0f, 100f);

        switch (tipo)
        {
            case TipoRecurso.Sugilita:
            case TipoRecurso.Fluorita:
                if (r < 60f) return 1;
                if (r < 92f) return 2;
                return 3;

            case TipoRecurso.PlantaRoja:
            case TipoRecurso.PlantaAzul:
            case TipoRecurso.FragmentoMetal:
                return r < 90f ? 1 : 2;

            default:
                return 1;
        }
    }
}