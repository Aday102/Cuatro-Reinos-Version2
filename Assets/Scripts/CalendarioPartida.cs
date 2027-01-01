using UnityEngine;

public enum TipoDia { Campamento, Bot, Jefe }

public class CalendarioPartida : MonoBehaviour {

    public TipoDia[] dias = {
        TipoDia.Campamento,
        TipoDia.Campamento,
        TipoDia.Bot,
        TipoDia.Bot,
        TipoDia.Bot,
        TipoDia.Bot,
        TipoDia.Jefe,
        TipoDia.Bot,
        TipoDia.Bot,
        TipoDia.Bot,
        TipoDia.Bot,
        TipoDia.Bot,
        TipoDia.Bot,
        TipoDia.Bot,
        TipoDia.Bot
    };

    public EjercitoRival[] bots = new EjercitoRival[3];

    public Unidad prefabJefe;
    public DatosUnidades fichaJefe;

    private int ultimo;

    public EjercitoRival BotAlAzar() {
        ultimo = (ultimo + Random.Range(1, 3)) % 3;
        return bots[ultimo];
    }
}