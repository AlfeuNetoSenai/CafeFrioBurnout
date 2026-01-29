using UnityEngine;

public class ChamadaMinigame : MonoBehaviour
{
    string[] alunos = {
        "Ana", "Bruno", "Carlos", "Daniela", "Eduardo",
        "Fernanda", "Gabriel", "Helena", "Igor", "Juliana",
        "Kaique", "Larissa", "Marcos", "Natalia", "Otavio",
        "Paula", "Rafael", "Sofia", "Thiago", "Vanessa"
    };

    int indiceAtual = 0;

    int estresse = 0;
    int autoridade = 50;

    bool aguardandoResposta = false;

    bool alunoPresente = false;
    bool alunoResponde = false;

    float tempoLimite = 3f;
    float tempoAtual = 0f;

    // Micro-eventos
    enum MicroEvento
    {
        Nenhum,
        Conversa,
        Ironia,
        ProblemaPessoal
    }

    MicroEvento eventoAtual = MicroEvento.Nenhum;

    void Start()
    {
        Debug.Log("CHAMADA INICIADA");
        ChamarProximoAluno();
    }

    void Update()
    {
        if (!aguardandoResposta)
            return;

        tempoAtual -= Time.deltaTime;

        if (tempoAtual <= 0f)
        {
            TempoEsgotado();
            return;
        }

        if (Input.GetKeyDown(KeyCode.P))
        {
            AvaliarResposta(true);
        }

        if (Input.GetKeyDown(KeyCode.F))
        {
            AvaliarResposta(false);
        }
    }

    void ChamarProximoAluno()
    {
        if (indiceAtual >= alunos.Length)
        {
            FinalizarChamada();
            return;
        }

        alunoPresente = Random.value > 0.25f;
        alunoResponde = Random.value > 0.30f;

        eventoAtual = SorteioEvento();

        tempoAtual = tempoLimite;
        aguardandoResposta = true;

        Debug.Log("Aluno: " + alunos[indiceAtual]);

        if (!alunoPresente)
            Debug.Log("(Nenhuma resposta)");
        else if (!alunoResponde)
            Debug.Log("(Aluno distraido / dormindo)");
        else
            Debug.Log("Presente!");

        MostrarEvento();

        Debug.Log("Tempo restante: " + tempoLimite + "s");
        Debug.Log("P = Presente | F = Falta");
    }

    MicroEvento SorteioEvento()
    {
        float r = Random.value;

        if (r < 0.15f) return MicroEvento.Conversa;
        if (r < 0.25f) return MicroEvento.Ironia;
        if (r < 0.35f) return MicroEvento.ProblemaPessoal;

        return MicroEvento.Nenhum;
    }

    void MostrarEvento()
    {
        if (eventoAtual == MicroEvento.Conversa)
            Debug.Log("Dois alunos conversam no fundo da sala.");

        if (eventoAtual == MicroEvento.Ironia)
            Debug.Log("O aluno responde com ironia.");

        if (eventoAtual == MicroEvento.ProblemaPessoal)
            Debug.Log("Um aluno chama o professor para falar de um problema pessoal.");
    }

    void AvaliarResposta(bool marcouPresenca)
    {
        aguardandoResposta = false;

        bool decisaoCorreta = false;

        if (!alunoPresente && !marcouPresenca)
            decisaoCorreta = true;

        if (alunoPresente && marcouPresenca)
            decisaoCorreta = true;

        int impactoEstresse = 0;
        int impactoAutoridade = 0;

        if (decisaoCorreta)
        {
            impactoAutoridade = 2;

            if (eventoAtual == MicroEvento.ProblemaPessoal)
                impactoAutoridade += 2;
        }
        else
        {
            impactoEstresse = 5;
            impactoAutoridade = -3;

            if (eventoAtual == MicroEvento.Conversa)
                impactoEstresse += 2;

            if (eventoAtual == MicroEvento.Ironia)
                impactoAutoridade -= 2;
        }

        estresse += impactoEstresse;
        autoridade += impactoAutoridade;

        Debug.Log(decisaoCorreta ? "Decisao correta." : "Erro na chamada.");

        indiceAtual++;
        ChamarProximoAluno();
    }

    void TempoEsgotado()
    {
        aguardandoResposta = false;

        Debug.Log("Tempo esgotado!");

        estresse += 7;
        autoridade -= 5;

        if (eventoAtual == MicroEvento.ProblemaPessoal)
            autoridade -= 2;

        indiceAtual++;
        ChamarProximoAluno();
    }

    void FinalizarChamada()
    {
        Debug.Log("CHAMADA FINALIZADA");
        Debug.Log(
            "Resultado -> " +
            "Estresse: " + estresse +
            " | Autoridade: " + autoridade
        );
    }
}
