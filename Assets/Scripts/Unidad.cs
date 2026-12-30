using UnityEngine;
using System.Collections.Generic;
using UnityEngine.AI; // Importamos la libreria para trabajar con el NavMeshAgent


public class Unidad : MonoBehaviour
{
    public DatosUnidades datos;
    public int jugadorAlQuePertenece;
    private Unidad enemigo;
    private static List<Unidad> todas = new List<Unidad>();
    private string nombre;
    private int vidaActual;
    private int ataque;
    private int armadura;
    private float velocidad;
    private float velAtaque;
    private float distanciaAtaque;
    private float tiempoDesdeElUltimoAtaque;
    private bool muerto = false;
    private bool peleaTerminada = false;
    private NavMeshAgent agente; // Creamos la variable que guarda el NavMeshAgent para poder usarlo. Aqui aún vale null
    public Transform barraVida; //??
    public int vidaMax;
    private Vector3 escalaInicialBarra; //??

    private Vector3 posicionGuardada;
    private Quaternion rotacionGuardada;
    public bool enBanquillo;

    void OnEnable()
    {
        todas.Add(this);
    }

    void OnDisable()
    {
        todas.Remove(this);
    }

    void Start()
    {
        agente = GetComponent<NavMeshAgent>(); // Aqui deja de valer null y empieza a apuntar al NavMeshAgent de la unidad.  
        
        if (datos == null)
        {
            Debug.LogError(gameObject.name + " no tiene DatosUnidades asignado");
            return;
        }

        nombre = datos.nombre;
        vidaActual = datos.vida;
        ataque = datos.ataque;
        armadura = datos.armadura;
        velocidad = datos.velocidadMovimiento;
        agente.speed = velocidad; // Le indicamos que utilice la d velocidad de la ficha de cada unidad.
        velAtaque = datos.velocidadAtaque;
        distanciaAtaque = datos.distanciaAtaque;
        agente.stoppingDistance = distanciaAtaque - 0.2f; // Distancia a la que se quedan los personajes cuando se encuentran.
        vidaMax = vidaActual;
        escalaInicialBarra = barraVida.localScale; //??

        CambiarColorBarra();
        ActualizarBarraVida();

        Debug.Log(nombre + " (equipo " + jugadorAlQuePertenece + ") Vida: " + vidaActual + " Ataque: " + ataque + " Defensa: " + armadura);
    }

    void Update()
    {
        if (!ColocadorTropas.enCombate || muerto || enBanquillo || peleaTerminada || datos == null) return; // Añadimos que no se peleen mientras estamos preparandolos ni tampoco los que se encuentran en el banquillo.

        if (enemigo == null || enemigo.muerto)
        {
            enemigo = BuscarEnemigo();

            if (enemigo == null)
            {
                peleaTerminada = true;
                // Indicamos que las unidades que están en el banquillo no pueden pelear.
                Debug.Log("Equipo " + jugadorAlQuePertenece + " ha ganado: " + nombre + " se queda sin enemigos");
                return;
            }
        }

        float distancia = Vector3.Distance(transform.position, enemigo.transform.position);

        if (distancia > distanciaAtaque)
        {
            // Sustituimos el MoveTowards. 
            // Le indicamos hacia donde tiene que moverse.
            agente.SetDestination(enemigo.transform.position); // Posicion del enemigo.

        }
        else
        {
            tiempoDesdeElUltimoAtaque += Time.deltaTime;
            if (tiempoDesdeElUltimoAtaque >= velAtaque)
            {
                Atacar();
                tiempoDesdeElUltimoAtaque = 0;
            }
        }
    }

    Unidad BuscarEnemigo()
    {
        Unidad masCercano = null;
        float menorDistancia = Mathf.Infinity;

        foreach (Unidad u in todas)
        {
            if (u == null || u.muerto) continue;
            if (u.jugadorAlQuePertenece == jugadorAlQuePertenece) continue;
            if (u.enBanquillo) continue; // Le colocamos la u ya que estamos preguntando por otra unidad, sin la u estaríamos preguntando por nosotros mismos.

            float d = Vector3.Distance(transform.position, u.transform.position);
            if (d < menorDistancia)
            {
                menorDistancia = d;
                masCercano = u;
            }
        }
        return masCercano;
    }

    public void Atacar()
    {
        int danio = ataque - enemigo.armadura;
        if (danio < 1)
        {
            danio = 1;
        }
        Debug.Log(nombre + " ataca a " + enemigo.nombre + " y le quita " + danio);
        enemigo.RecibirDanio(danio);
    }

    public void RecibirDanio(int cantidad)
    {
        if (muerto) return;

        vidaActual -= cantidad;
        if (vidaActual <= 0)
        {
            vidaActual = 0;
            muerto = true;
            ActualizarBarraVida();
            Debug.Log(nombre + " ha muerto");
            gameObject.SetActive(false);
        }
        else
        {
            ActualizarBarraVida();
            Debug.Log(nombre + " tiene " + vidaActual + " de vida");
        }
    }

    public bool EstaMuerto() {
        return muerto;
    }

    public void GuardarPosicion() {
        posicionGuardada = transform.position;
        rotacionGuardada = transform.rotation;
    }

    public void Restaurar() {
        gameObject.SetActive(true);
        vidaActual = vidaMax;
        muerto = false;
        peleaTerminada = false;
        enemigo = null;
        tiempoDesdeElUltimoAtaque = 0;
        ActualizarBarraVida();

        agente.enabled = false;
        transform.position = posicionGuardada;
        transform.rotation = rotacionGuardada;
        agente.enabled = true;
    }



    void CambiarColorBarra()
    {
        Renderer render =
        barraVida.GetComponent<Renderer>();

        if (jugadorAlQuePertenece == 1)
        { // Asignamos el color azul para el equipo 1.
            GetComponent<Renderer>().material.color = Color.blue;
            render.material.color = Color.blue;
        }
        else
        { // Y el color rojo para el equipo 2.
            GetComponent<Renderer>().material.color = Color.red;
            render.material.color = Color.red;
        }
    }

    void ActualizarBarraVida()
    {
        float porcentajeVida = (float)vidaActual / vidaMax;

        barraVida.localScale = new Vector3(
            escalaInicialBarra.x,
            escalaInicialBarra.y,
            escalaInicialBarra.z * porcentajeVida
        );
    }
}