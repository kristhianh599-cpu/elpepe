using UnityEngine;
using UnityEngine.UI;

public class SpawnerCiclicoControlado : MonoBehaviour
{
    public GameObject[] limitScene;
    public GameObject prefab;
    public int cantidadPorGrupo = 3;
    public float intervaloEntreGrupos = 3f;
    public float duracionTotal = 15f;

    public Button botonInicio;
    public Text textoTiempo;
    public Text textoResultado;

    private float tiempoInicio;
    private float tiempoUltimoGrupo;
    private bool cicloActivo = false;
    private GameObject[] grupoActual;
    private int totalInstanciados = 0;

    void Update()
    {
        if (!cicloActivo) return;

        float tiempoRestante = duracionTotal - (Time.time - tiempoInicio);
        textoTiempo.text = "Tiempo restante: " + Mathf.Ceil(tiempoRestante) + "s";

        if (tiempoRestante <= 0)
        {
            FinalizarCiclo();
            return;
        }

        if (Time.time - tiempoUltimoGrupo >= intervaloEntreGrupos)
        {
            InstanciarGrupo();
            tiempoUltimoGrupo = Time.time;
        }
    }

    public void IniciarCiclo()
    {
        if (cicloActivo) return;

        tiempoInicio = Time.time;
        tiempoUltimoGrupo = Time.time - intervaloEntreGrupos;
        cicloActivo = true;
        totalInstanciados = 0;
        textoResultado.text = "";
        botonInicio.interactable = false;
    }

    void InstanciarGrupo()
    {
        if (grupoActual != null)
        {
            foreach (GameObject obj in grupoActual)
            {
                if (obj != null) Destroy(obj);
            }
        }

        grupoActual = new GameObject[cantidadPorGrupo];
        for (int i = 0; i < cantidadPorGrupo; i++)
        {
            Vector3 posicion = GenerarPosicionAleatoria();
            grupoActual[i] = Instantiate(prefab, posicion, Quaternion.identity);
            totalInstanciados++;
        }
    }

    void FinalizarCiclo()
    {
        if (grupoActual != null)
        {
            foreach (GameObject obj in grupoActual)
            {
                if (obj != null) Destroy(obj);
            }
        }

        cicloActivo = false;
        botonInicio.interactable = true;
        textoTiempo.text = "Tiempo finalizado";
        textoResultado.text = "Mataste a " + totalInstanciados;
    }

    Vector3 GenerarPosicionAleatoria()
    {
        float minX = Mathf.Min(limitScene[0].transform.position.x, limitScene[1].transform.position.x,
                               limitScene[2].transform.position.x, limitScene[3].transform.position.x);
        float maxX = Mathf.Max(limitScene[0].transform.position.x, limitScene[1].transform.position.x,
                               limitScene[2].transform.position.x, limitScene[3].transform.position.x);

        float minY = Mathf.Min(limitScene[0].transform.position.y, limitScene[1].transform.position.y,
                               limitScene[2].transform.position.y, limitScene[3].transform.position.y);
        float maxY = Mathf.Max(limitScene[0].transform.position.y, limitScene[1].transform.position.y,
                               limitScene[2].transform.position.y, limitScene[3].transform.position.y);

        float minZ = Mathf.Min(limitScene[0].transform.position.z, limitScene[1].transform.position.z,
                               limitScene[2].transform.position.z, limitScene[3].transform.position.z);
        float maxZ = Mathf.Max(limitScene[0].transform.position.z, limitScene[1].transform.position.z,
                               limitScene[2].transform.position.z, limitScene[3].transform.position.z);

        float posX = Random.Range(minX, maxX);
        float posY = Random.Range(minY, maxY);
        float posZ = Random.Range(minZ, maxZ);

        return new Vector3(posX, posY, posZ);
    }
}
