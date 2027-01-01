using UnityEngine;

public enum Fase { Preparacion, Combate, Resultado }

public class GestorFases : MonoBehaviour {

    public static Fase faseActual;

    public float segundosPreparacion = 25;
    public float segundosCombate = 25;
    public float segundosResultado = 5;

    public int vida = 40;
    public int oroBase = 5;

    public Unidad prefabCriatura;
    public DatosUnidades fichaCriatura;
    public int botin = 3;

    private ColocadorTropas colocador;
    private Arbitro arbitro;
    private InterfazJuego interfaz;
    private CalendarioPartida calendario;

    private int dia = 1;
    private float tiempo;
    private string texto = "Preparación";

    void Start() {
        colocador = FindAnyObjectByType<ColocadorTropas>();
        arbitro = FindAnyObjectByType<Arbitro>();
        interfaz = FindAnyObjectByType<InterfazJuego>();
        calendario = FindAnyObjectByType<CalendarioPartida>();

        faseActual = Fase.Preparacion;
        tiempo = segundosPreparacion;
        Invoke(nameof(EmpezarPreparacion), 0.1f);
    }

    void Update() {
        tiempo -= Time.deltaTime;

        switch (faseActual) {
            case Fase.Preparacion:
                if (tiempo <= 0) EmpezarCombate();
                break;

            case Fase.Combate:
                if (tiempo <= 0 || HayUnEquipoMuerto()) EmpezarResultado();
                break;

            case Fase.Resultado:
                if (tiempo <= 0) SiguienteDia();
                break;
        }

        interfaz.Escribir("labelVida", "Vida: " + vida);
        interfaz.Escribir("labelFase", texto + ": " + Mathf.CeilToInt(tiempo) + " s");
    }

    void EmpezarPreparacion() {
        faseActual = Fase.Preparacion;
        tiempo = segundosPreparacion;
        texto = "Preparación";
        interfaz.Escribir("labelDia", "Día " + dia);

        LimpiarEnemigos();
        CrearRivalDeHoy();
    }

    public void EmpezarCombate() {
        if (faseActual != Fase.Preparacion) return;

        faseActual = Fase.Combate;
        tiempo = segundosCombate;
        texto = "Combate";
        colocador.EmpezarCombate();
    }

    void EmpezarResultado() {
        faseActual = Fase.Resultado;
        tiempo = segundosResultado;
        ColocadorTropas.enCombate = false;

        if (colocador.TodosMuertos(arbitro.equipoRojo)) {
            texto = "Has ganado";
            if (calendario.dias[dia - 1] == TipoDia.Campamento) interfaz.CambiarOro(botin);
        } else if (colocador.TodosMuertos(arbitro.equipoAzul)) {
            texto = "Has perdido";
            PerderVida();
        } else {
            texto = "Se acabó el tiempo";
        }

        interfaz.CambiarOro(oroBase);
    }

    void PerderVida() {
        if (dia <= 5) vida -= 2;
        else if (dia <= 8) vida -= 4;
        else if (dia <= 11) vida -= 6;
        else vida -= 8;

        foreach (Unidad rival in arbitro.equipoRojo) {
            if (!rival.EstaMuerto()) vida--;
        }

        if (vida < 0) vida = 0;
    }

    void SiguienteDia() {
        colocador.TerminarCombate();

        if (vida == 0) {
            interfaz.MostrarFinal("DERROTA");
            enabled = false;
        } else if (dia == 15) {
            interfaz.MostrarFinal("VICTORIA");
            enabled = false;
        } else {
            dia++;
            EmpezarPreparacion();
        }
    }

    bool HayUnEquipoMuerto() {
        return colocador.TodosMuertos(arbitro.equipoAzul) || colocador.TodosMuertos(arbitro.equipoRojo);
    }

    void CrearRivalDeHoy() {
        switch (calendario.dias[dia - 1]) {
            case TipoDia.Campamento:
                interfaz.Escribir("labelRival", "Rival: Campamento");
                CrearCampamento();
                break;

            case TipoDia.Bot:
                CrearBot(calendario.BotAlAzar());
                break;

            case TipoDia.Jefe:
                interfaz.Escribir("labelRival", "Rival: Jefe");
                CrearRival(calendario.prefabJefe, calendario.fichaJefe, 0);
                break;
        }
    }

    void CrearBot(EjercitoRival bot) {
        interfaz.Escribir("labelRival", "Rival: " + bot.name);

        Unidad tropa = bot.Tropa(dia);
        for (int i = 0; i < bot.Cantidad(dia); i++) {
            CrearRival(tropa, tropa.datos, i * 2.5f - 5);
        }
    }

    void CrearRival(Unidad prefab, DatosUnidades ficha, float z) {
        Unidad rival = Instantiate(prefab, new Vector3(-6, 0.5f, z), Quaternion.identity);
        rival.jugadorAlQuePertenece = 2;
        rival.datos = ficha;
        arbitro.equipoRojo.Add(rival);
    }

    void CrearCampamento() {
        CrearCriatura(-2.5f);
        CrearCriatura(0);
        CrearCriatura(2.5f);
    }

    void CrearCriatura(float z) {
        Unidad criatura = Instantiate(prefabCriatura, new Vector3(-6, 0.5f, z), Quaternion.identity);
        criatura.jugadorAlQuePertenece = 0;
        criatura.datos = fichaCriatura;
        arbitro.equipoRojo.Add(criatura);
    }

    void LimpiarEnemigos() {
        foreach (Unidad enemigo in arbitro.equipoRojo) {
            Destroy(enemigo.gameObject);
        }
        arbitro.equipoRojo.Clear();
    }
}

