
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using System.Collections;

public class EnemShooterTests
{
    private GameObject enemigoObject;
    private GameObject balaPrefab;
    private GameObject puntoDisparoObject;

    private enem_Shooter shooterScript;

    [SetUp]
    public void SetUp()
    {
        // Crear prefab de bala.
        balaPrefab = new GameObject("BalaPrefab");
        balaPrefab.AddComponent<Rigidbody2D>();
        balaPrefab.AddComponent<bullet>();

        // Crear punto de disparo.
        puntoDisparoObject = new GameObject("PuntoDisparo");

        // Crear enemigo.
        enemigoObject = new GameObject("EnemigoShooter");
        shooterScript = enemigoObject.AddComponent<enem_Shooter>();

        // Configurar referencias.
        shooterScript.balaPrefab = balaPrefab;
        shooterScript.puntoDisparo = puntoDisparoObject.transform;

        // Configurar velocidades.
        shooterScript.velocidadBala = 5f;
        shooterScript.velocidadBalaCargada = 15f;

        // Configurar intervalo.
        shooterScript.tiempoEntreDisparos = 2f;

        // Evitar que Unity ejecute Update automaticamente.
        shooterScript.enabled = false;
    }

    [TearDown]
    public void TearDown()
    {
        // Eliminar balas creadas durante las pruebas.
        bullet[] balas = Object.FindObjectsOfType<bullet>();

        foreach (bullet bala in balas)
        {
            if (bala != null && bala.gameObject != balaPrefab)
            {
                Object.DestroyImmediate(bala.gameObject);
            }
        }

        if (enemigoObject != null)
            Object.DestroyImmediate(enemigoObject);

        if (puntoDisparoObject != null)
            Object.DestroyImmediate(puntoDisparoObject);

        if (balaPrefab != null)
            Object.DestroyImmediate(balaPrefab);
    }

    private void EjecutarUpdate()
    {
        MethodInfo metodo = typeof(enem_Shooter).GetMethod(
            "Update",
            BindingFlags.NonPublic | BindingFlags.Instance
        );

        Assert.IsNotNull(metodo, "No se encontro el metodo Update.");

        metodo.Invoke(shooterScript, null);
    }

    private void EjecutarDisparar(bool tiroCargado)
    {
        MethodInfo metodo = typeof(enem_Shooter).GetMethod(
            "Disparar",
            BindingFlags.NonPublic | BindingFlags.Instance
        );

        Assert.IsNotNull(metodo, "No se encontro el metodo Disparar.");

        metodo.Invoke(shooterScript, new object[] { tiroCargado });
    }

    private void SetPrivateField(object objeto, string nombre, object valor)
    {
        FieldInfo campo = objeto.GetType().GetField(
            nombre,
            BindingFlags.NonPublic | BindingFlags.Instance
        );

        Assert.IsNotNull(campo, "No se encontro el campo: " + nombre);

        campo.SetValue(objeto, valor);
    }

    private float GetPrivateField<T>(object objeto, string nombre)
    {
        FieldInfo campo = objeto.GetType().GetField(
            nombre,
            BindingFlags.NonPublic | BindingFlags.Instance
        );

        Assert.IsNotNull(campo, "No se encontro el campo: " + nombre);

        return (float)campo.GetValue(objeto);
    }

    private bullet[] ObtenerBalas()
    {
        bullet[] todasLasBalas = Object.FindObjectsOfType<bullet>();

        System.Collections.Generic.List<bullet> resultado =
            new System.Collections.Generic.List<bullet>();

        foreach (bullet bala in todasLasBalas)
        {
            if (bala != null && bala.gameObject != balaPrefab)
            {
                resultado.Add(bala);
            }
        }

        return resultado.ToArray();
    }

    [Test]
    public void Update_BeforeShootingInterval_DoesNotShoot()
    {
        SetPrivateField(shooterScript, "cronometro", 1f);

        EjecutarUpdate();

        Assert.AreEqual(0, ObtenerBalas().Length);
    }

    [Test]
    public void Update_AfterShootingInterval_CreatesBullet()
    {
        SetPrivateField(shooterScript, "cronometro", 2f);

        EjecutarUpdate();

        Assert.AreEqual(1, ObtenerBalas().Length);
    }

    [Test]
    public void Disparar_NormalShot_UsesNormalSpeed()
    {
        EjecutarDisparar(false);

        bullet[] balas = ObtenerBalas();

        Assert.AreEqual(1, balas.Length);
        Assert.AreEqual(5f, balas[0].velocidad, 0.01f);
    }

    [Test]
    public void Disparar_ChargedShot_UsesChargedSpeed()
    {
        EjecutarDisparar(true);

        bullet[] balas = ObtenerBalas();

        Assert.AreEqual(1, balas.Length);
        Assert.AreEqual(15f, balas[0].velocidad, 0.01f);
    }

    [UnityTest]
    public IEnumerator Update_FourthShot_IsCharged()
    {
        // Ejecutar los tres primeros disparos normales.
        for (int i = 0; i < 3; i++)
        {
            SetPrivateField(shooterScript, "cronometro", 2f);

            EjecutarUpdate();

            yield return null;
        }

        // Guardar las balas existentes antes del cuarto disparo.
        bullet[] balasAnteriores = ObtenerBalas();

        // Ejecutar el cuarto disparo.
        SetPrivateField(shooterScript, "cronometro", 2f);

        EjecutarUpdate();

        yield return null;

        // Buscar exclusivamente el proyectil nuevo.
        bullet balaNueva = null;

        foreach (bullet bala in ObtenerBalas())
        {
            if (System.Array.IndexOf(balasAnteriores, bala) == -1)
            {
                balaNueva = bala;
                break;
            }
        }

        Assert.IsNotNull(
            balaNueva,
            "No se ha creado el cuarto proyectil."
        );

        Assert.AreEqual(
            15f,
            balaNueva.velocidad,
            0.01f,
            "El cuarto disparo deberia utilizar la velocidad cargada."
        );
    }
}
