using UnityEngine;

public class CorrecaoAtividadesMinigame : MonoBehaviour
{
    int totalAtividades = 15;
    int atividadesCorrigidas = 0;

    int estresse = 0;

    float tempoTotal = 30f; // duração do período
    float tempoAtual;

    bool distracaoAtiva = false;

    enum TipoDistracao
    {
        Nenhuma,
        Conversa,
        Cola
    }

    TipoDistracao distracaoAtual = TipoDistracao.Nenhuma;

    void Start()
    {
        tempoAtual = tempoTotal;
        Debug.Log("MINIGAME: CORRECAO DE ATIVIDADES INICIADO");
        Debug.Log("C = Corrigir | E = Olhar a sala");
    }

    void Update()
    {
        tempoAtual -= Time.deltaTime;

        if (tempoAtual <= 0f)
        {
            FinalizarMinigame();
            return;
        }

        // Chance de surgir distração
        if (!distracaoAtiva && Random.value < 0.005f)
        {
            AtivarDistracao();
        }

        if (Input.GetKeyDown(KeyCode.C))
        {
            CorrigirAtividade();
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            ObservarSala();
        }
    }

    void CorrigirAtividade()
    {
        if (distracaoAtiva)
        {
            Debug.Log("Voce tentou corrigir ignorando a distracao!");
            estresse += 3;
            return;
        }

        if (atividadesCorrigidas < totalAtividades)
        {
            atividadesCorrigidas++;
            Debug.Log("Atividade corrigida (" +
                atividadesCorrigidas + "/" + totalAtividades + ")");
        }
    }

    void AtivarDistracao()
    {
        distracaoAtiva = true;

        float r = Random.value;

        if (r < 0.5f)
            distracaoAtual = TipoDistracao.Conversa;
        else
            distracaoAtual = TipoDistracao.Cola;

        if (distracaoAtual == TipoDistracao.Conversa)
            Debug.Log("⚠ Alunos conversando no fundo da sala!");
        else
            Debug.Log("🚨 Possivel cola entre alunos!");
    }

    void ObservarSala()
    {
        if (!distracaoAtiva)
        {
            Debug.Log("Sala tranquila.");
            return;
        }

        Debug.Log("Distracao resolvida.");
        distracaoAtiva = false;
        distracaoAtual = TipoDistracao.Nenhuma;
    }

    void FinalizarMinigame()
    {
        Debug.Log("MINIGAME FINALIZADO");

        Debug.Log(
            "Atividades corrigidas: " +
            atividadesCorrigidas + "/" + totalAtividades
        );

        Debug.Log("Estresse final: " + estresse);

        enabled = false;
    }
}
