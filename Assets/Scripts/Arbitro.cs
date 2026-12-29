using UnityEngine;
using System.Collections.Generic;

public class Arbitro : MonoBehaviour
{
    public List<Unidad> equipoAzul = new List<Unidad>(); 
    public List<Unidad> equipoRojo = new List<Unidad>();
    public ColocadorTropas colocador;


    void Start()
    {
        Unidad[] unidades = FindObjectsByType<Unidad>(
            FindObjectsSortMode.None
        );

        foreach (Unidad u in unidades)
        {
            if (u.jugadorAlQuePertenece == 1)
            {
                equipoAzul.Add(u);
            }
            else
            {
                equipoRojo.Add(u);
            }
        }
    }

    void Update()
    {
        equipoAzul.RemoveAll(u => u == null);
        equipoRojo.RemoveAll(u => u == null);
    }

    public void IniciarCombate() {
        // Desde aqui el arbitro llama a EmpezarCombate del colocador.
        colocador.EmpezarCombate();
    }
}