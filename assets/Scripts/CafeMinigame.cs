using UnityEngine;

public enum TipoDeCafe
{
    Forte,
    Fraco,
    Requentado
}

public enum MetodoDePreparo
{
    Calmo,
    Rapido,
    Cafeteira
}

public enum Complemento
{
    ComAcucar,
    SemAcucar
}

public class CafeMinigame : MonoBehaviour
{
    int bemEstar = 50;
    int cansaco = 50;
    int ansiedade = 0;

    bool tipoEscolhido = false;
    bool preparoEscolhido = false;
    bool complementoEscolhido = false;

    TipoDeCafe tipoAtual;
    MetodoDePreparo preparoAtual;

    void Start()
    {
        Debug.Log("ETAPA 1 - Escolha o TIPO de cafe");
        Debug.Log("1 - Forte | 2 - Fraco | 3 - Requentado");
    }

    void Update()
    {
        if (!tipoEscolhido)
        {
            EscolherTipo();
            return;
        }

        if (!preparoEscolhido)
        {
            EscolherPreparo();
            return;
        }

        if (!complementoEscolhido)
        {
            EscolherComplemento();
            return;
        }
    }

    // -------- ETAPA 1 --------
    void EscolherTipo()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            tipoAtual = TipoDeCafe.Forte;
            tipoEscolhido = true;
            Debug.Log("Tipo escolhido: Cafe Forte");
            Debug.Log("ETAPA 2 - Escolha o PREPARO (Q - Passar com calma / W - Passar rápido / E - Cafeteira da escola )");
        }

        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            tipoAtual = TipoDeCafe.Fraco;
            tipoEscolhido = true;
            Debug.Log("Tipo escolhido: Cafe Fraco");
            Debug.Log("ETAPA 2 - Escolha o PREPARO (Q / W / E)");
        }

        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            tipoAtual = TipoDeCafe.Requentado;
            tipoEscolhido = true;
            Debug.Log("Tipo escolhido: Cafe Requentado");
            Debug.Log("ETAPA 2 - Escolha o PREPARO (Q / W / E)");
        }
    }

    // -------- ETAPA 2 --------
    void EscolherPreparo()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            preparoAtual = MetodoDePreparo.Calmo;
            preparoEscolhido = true;
            Debug.Log("Preparo escolhido: Passar com calma");
            Debug.Log("ETAPA 3 - Escolha o COMPLEMENTO (A / S)");
        }

        if (Input.GetKeyDown(KeyCode.W))
        {
            preparoAtual = MetodoDePreparo.Rapido;
            preparoEscolhido = true;
            Debug.Log("Preparo escolhido: Passar rapido");
            Debug.Log("ETAPA 3 - Escolha o COMPLEMENTO (A / S)");
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            preparoAtual = MetodoDePreparo.Cafeteira;
            preparoEscolhido = true;
            Debug.Log("Preparo escolhido: Cafeteira da escola");
            Debug.Log("ETAPA 3 - Escolha o COMPLEMENTO (A / S)");
        }
    }

    // -------- ETAPA 3 --------
    void EscolherComplemento()
    {
        if (Input.GetKeyDown(KeyCode.A))
        {
            AplicarEfeitos(Complemento.ComAcucar);
        }

        if (Input.GetKeyDown(KeyCode.S))
        {
            AplicarEfeitos(Complemento.SemAcucar);
        }
    }

    // -------- RESULTADO FINAL --------
    void AplicarEfeitos(Complemento complemento)
    {
        complementoEscolhido = true;

        // EFEITO DO TIPO
        if (tipoAtual == TipoDeCafe.Forte)
        {
            cansaco -= 20;
            ansiedade += 10;
        }

        if (tipoAtual == TipoDeCafe.Fraco)
        {
            cansaco -= 10;
        }

        if (tipoAtual == TipoDeCafe.Requentado)
        {
            cansaco -= 5;
            bemEstar -= 10;
        }

        // EFEITO DO PREPARO
        if (preparoAtual == MetodoDePreparo.Calmo)
        {
            bemEstar += 5;
        }

        if (preparoAtual == MetodoDePreparo.Rapido)
        {
            ansiedade += 5;
        }

        // EFEITO DO COMPLEMENTO
        if (complemento == Complemento.ComAcucar)
        {
            bemEstar += Random.Range(0, 6); // 0 a 5
            Debug.Log("Complemento: Com acucar");
        }

        if (complemento == Complemento.SemAcucar)
        {
            bemEstar += 2;
            Debug.Log("Complemento: Sem acucar");
        }

        Debug.Log("Cafe finalizado.");
        MostrarEstado();
    }

    void MostrarEstado()
    {
        Debug.Log(
            "ESTADO FINAL -> " +
            "Bem-estar: " + bemEstar +
            " | Cansaco: " + cansaco +
            " | Ansiedade: " + ansiedade
        );
    }
}
