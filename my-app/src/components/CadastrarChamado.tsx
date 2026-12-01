import { useState } from "react";
import { Chamado } from "../../models/Chamado";
import axios from "axios";

function CadastrarChamado() {
    const [nome, setNome] = useState("");
    const [autor, setAutor] = useState("");

    function submeterChamado(e: any) {
        e.preventDefault();
        enviarChamadoAPI();

    }

    async function enviarChamadoAPI() {
        const chamado: Chamado = {
            status
        }

        try {
            const resposta = await axios.post("http://localhost:5152/api/chamado/cadastrar", chamado);
            console.log(resposta.data);
        } catch (error) {
            console.log(error);
        }
    }

    return (
        <div>
            <form onSubmit={submeterChamado}>
                <h1>Chamado Aberto</h1>
            </form>
        </div>
    );
}

export default CadastrarChamado;