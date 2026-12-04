using UnityEngine;
using System.Collections.Generic;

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
        velAtaque = datos.velocidadAtaque;
        distanciaAtaque = datos.distanciaAtaque;

        Debug.Log(nombre + " (equipo " + jugadorAlQuePertenece + ") Vida: " + vidaActual + " Ataque: " + ataque + " Defensa: " + armadura);
    }

    void Update()
    {
        if (muerto || peleaTerminada || datos == null) return;

        if (enemigo == null || enemigo.muerto)
        {
            enemigo = BuscarEnemigo();

            if (enemigo == null)
            {
                peleaTerminada = true;
                Debug.Log("Equipo " + jugadorAlQuePertenece + " ha ganado: " + nombre + " se queda sin enemigos");
                return;
            }
        }

        float distancia = Vector3.Distance(transform.position, enemigo.transform.position);

        if (distancia > distanciaAtaque)
        {
            transform.position = Vector3.MoveTowards(transform.position,
                enemigo.transform.position, velocidad * Time.deltaTime);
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
            Debug.Log(nombre + " ha muerto");
            Destroy(gameObject);
        }
        else
        {
            Debug.Log(nombre + " tiene " + vidaActual + " de vida");
        }
    }
}