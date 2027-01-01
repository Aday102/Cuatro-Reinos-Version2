using UnityEngine;

[CreateAssetMenu(menuName = "Scriptable Objects/EjercitoRival")]
public class EjercitoRival : ScriptableObject {

    public Unidad tropaPrincipio;
    public int cantidadPrincipio = 3;

    public Unidad tropaMitad;
    public int cantidadMitad = 4;

    public Unidad tropaFinal;
    public int cantidadFinal = 5;

    public Unidad Tropa(int dia) {
        if (dia <= 5) return tropaPrincipio;
        if (dia <= 10) return tropaMitad;
        return tropaFinal;
    }

    public int Cantidad(int dia) {
        if (dia <= 5) return cantidadPrincipio;
        if (dia <= 10) return cantidadMitad;
        return cantidadFinal;
    }
}
