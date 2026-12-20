// Elementos de Autenticação e Telas Principais
const telaAuth = document.getElementById("tela-auth");
const telaDiario = document.getElementById("tela-diario");
const statusAuth = document.getElementById("status-auth");

// Abas e Formulários de Autenticação (Entrar, Criar Conta, Esqueci a Senha)
const btnAbaLogin = document.getElementById("btn-aba-login");
const btnAbaCadastro = document.getElementById("btn-aba-cadastro");
const btnAbaRecuperar = document.getElementById("btn-aba-recuperar");
const formLogin = document.getElementById("form-login");
const formCadastro = document.getElementById("form-cadastro");
const formRecuperar = document.getElementById("form-recuperar");

// Prévia da foto de perfil na tela de cadastro
const cadFotoInput = document.getElementById("cad-foto");
const previewAvatarCad = document.getElementById("preview-avatar-cad");

// Elementos da barra superior do Perfil Logado
const nomeUsuarioLogado = document.getElementById("nome-usuario-logado");
const imgPerfilUsuario = document.getElementById("img-perfil-usuario");
const inputTrocarFoto = document.getElementById("input-trocar-foto");
const btnSair = document.getElementById("btn-sair");

// Formulário de Nova Memória e Pré-visualização da Foto do Dia
const formDiario = document.getElementById("form-diario");
const inputFotoDiario = document.getElementById("foto");
const caixaPreview = document.getElementById("caixa-preview");
const imgPreview = document.getElementById("img-preview");
const btnRemoverPreview = document.getElementById("btn-remover-preview");
const statusTexto = document.getElementById("status");

// Filtro por Data e Navegação de Balões Flutuantes
const filtroData = document.getElementById("filtro-data");
const btnLimparFiltro = document.getElementById("btn-limpar-filtro");
const contadorBaloes = document.getElementById("contador-baloes");
const containerBalao = document.getElementById("container-balao");
const btnAnterior = document.getElementById("btn-anterior");
const btnProximo = document.getElementById("btn-proximo");

// Estado global em memória no navegador para guardar os balões e o índice atual
let registrosAtuais = [];
let indiceBalaoAtual = 0;

// Função auxiliar que gera a URL segura do avatar automático com as iniciais do nome
function gerarUrlAvatarPadrao(nomeUsuario) {
  // Cria o objeto URL apontando para o serviço gratuito UI Avatars
  const urlAvatar = new URL("https://ui-avatars.com");
  // Define o caminho exato da API
  urlAvatar.pathname = "/api/";
  // Adiciona o nome do usuário e as cores de fundo e texto
  urlAvatar.searchParams.set("name", nomeUsuario || "Usuario");
  urlAvatar.searchParams.set("background", "2563eb");
  urlAvatar.searchParams.set("color", "ffffff");
  // Retorna o link completo em texto
  return urlAvatar.toString();
}

// =========================================================================
// 1. NAVEGAÇÃO ENTRE ABAS (ENTRAR / CRIAR CONTA / ESQUECI A SENHA)
// =========================================================================
function ativarAba(abaSelecionada) {
  // Remove o destaque de todas as abas e esconde todos os formulários
  [btnAbaLogin, btnAbaCadastro, btnAbaRecuperar].forEach(function (b) {
    b.classList.remove("ativa");
  });
  [formLogin, formCadastro, formRecuperar].forEach(function (f) {
    f.classList.add("oculto");
  });
  statusAuth.textContent = "";

  // Ativa apenas a aba e o formulário escolhidos
  if (abaSelecionada === "login") {
    btnAbaLogin.classList.add("ativa");
    formLogin.classList.remove("oculto");
  } else if (abaSelecionada === "cadastro") {
    btnAbaCadastro.classList.add("ativa");
    formCadastro.classList.remove("oculto");
  } else if (abaSelecionada === "recuperar") {
    btnAbaRecuperar.classList.add("ativa");
    formRecuperar.classList.remove("oculto");
  }
}

// Conecta os cliques nos botões das abas
btnAbaLogin.addEventListener("click", function () { ativarAba("login"); });
btnAbaCadastro.addEventListener("click", function () { ativarAba("cadastro"); });
btnAbaRecuperar.addEventListener("click", function () { ativarAba("recuperar"); });

// Pré-visualização instantânea da foto de perfil ao escolher arquivo no cadastro
cadFotoInput.addEventListener("change", function () {
  const arquivo = cadFotoInput.files[0];
  if (arquivo) {
    previewAvatarCad.src = URL.createObjectURL(arquivo);
  }
});

// =========================================================================
// 2. AUTENTICAÇÃO, TROCA DE FOTO DE PERFIL E RECUPERAÇÃO DE SENHA
// =========================================================================
async function verificarSessao() {
  try {
    // Pergunta ao backend C# se existe um cookie de login válido
    const resposta = await fetch("/api/auth/eu");
    if (resposta.ok) {
      const usuario = await resposta.json();
      nomeUsuarioLogado.textContent = usuario.nome;

      // Usa a foto salva pelo usuário ou gera o avatar automático com as iniciais
      imgPerfilUsuario.src = usuario.fotoPerfil
        ? usuario.fotoPerfil
        : gerarUrlAvatarPadrao(usuario.nome);

      // Esconde a tela de login e abre o diário privado
      telaAuth.classList.add("oculto");
      telaDiario.classList.remove("oculto");
      await carregarRegistros();
    } else {
      // Se não estiver logado, exibe apenas a tela de login
      telaDiario.classList.add("oculto");
      telaAuth.classList.remove("oculto");
    }
  } catch (erro) {
    telaAuth.classList.remove("oculto");
  }
}

// Cadastro de nova conta com FormData (envia texto + foto de perfil)
formCadastro.addEventListener("submit", async function (evento) {
  evento.preventDefault();
  statusAuth.textContent = "Criando sua conta...";

  const dadosForm = new FormData(formCadastro);
  const resposta = await fetch("/api/auth/registrar", {
    method: "POST",
    body: dadosForm
  });

  const dados = await resposta.json();
  if (resposta.ok) {
    formCadastro.reset();
    previewAvatarCad.src = gerarUrlAvatarPadrao("Novo Usuario");
    ativarAba("login");
  }
  statusAuth.textContent = dados.mensagem;
});

// Recuperação / Redefinição de senha
formRecuperar.addEventListener("submit", async function (evento) {
  evento.preventDefault();
  statusAuth.textContent = "Verificando palavra de segurança...";

  const corpo = {
    email: document.getElementById("rec-email").value,
    palavraSeguranca: document.getElementById("rec-palavra").value,
    novaSenha: document.getElementById("rec-nova-senha").value
  };

  const resposta = await fetch("/api/auth/recuperar-senha", {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(corpo)
  });

  const dados = await resposta.json();
  if (resposta.ok) {
    formRecuperar.reset();
    ativarAba("login");
  }
  statusAuth.textContent = dados.mensagem;
});

// Login
formLogin.addEventListener("submit", async function (evento) {
  evento.preventDefault();
  statusAuth.textContent = "Entrando...";

  const corpo = {
    email: document.getElementById("login-email").value,
    senha: document.getElementById("login-senha").value
  };

  const resposta = await fetch("/api/auth/login", {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(corpo)
  });

  const dados = await resposta.json();
  if (resposta.ok) {
    formLogin.reset();
    statusAuth.textContent = "";
    await verificarSessao();
  } else {
    statusAuth.textContent = dados.mensagem || "Erro ao entrar.";
  }
});

// Trocar foto de perfil clicando no avatar na barra superior
inputTrocarFoto.addEventListener("change", async function () {
  const arquivo = inputTrocarFoto.files[0];
  if (!arquivo) return;

  const formData = new FormData();
  formData.append("fotoPerfil", arquivo);

  const resposta = await fetch("/api/auth/foto-perfil", {
    method: "POST",
    body: formData
  });

  if (resposta.ok) {
    const dados = await resposta.json();
    imgPerfilUsuario.src = dados.fotoPerfil;
    statusTexto.textContent = "Foto de perfil atualizada!";
  }
});

// Logout
btnSair.addEventListener("click", async function () {
  await fetch("/api/auth/logout", { method: "POST" });
  registrosAtuais = [];
  await verificarSessao();
});

// =========================================================================
// 3. PRÉ-VISUALIZAÇÃO DA FOTO DO DIA ANTES DE SALVAR
// =========================================================================
inputFotoDiario.addEventListener("change", function () {
  const arquivo = inputFotoDiario.files[0];
  if (arquivo) {
    imgPreview.src = URL.createObjectURL(arquivo);
    caixaPreview.classList.remove("oculto");
  } else {
    caixaPreview.classList.add("oculto");
  }
});

// Botão para cancelar/remover a foto antes de salvar o registro
btnRemoverPreview.addEventListener("click", function () {
  inputFotoDiario.value = "";
  imgPreview.src = "";
  caixaPreview.classList.add("oculto");
});

// =========================================================================
// 4. BALÕES FLUTUANTES, SETAS DE ROLAGEM E FILTRO POR DATA
// =========================================================================
async function carregarRegistros() {
  // Se o usuário escolheu uma data no calendário, envia como parâmetro na URL
  const dataSelecionada = filtroData.value;
  const url = dataSelecionada
    ? "/api/diario?data=" + encodeURIComponent(dataSelecionada)
    : "/api/diario";

  const resposta = await fetch(url);
  if (!resposta.ok) return;

  registrosAtuais = await resposta.json();
  indiceBalaoAtual = 0;
  renderizarBalaoAtual();
}

function renderizarBalaoAtual() {
  const total = registrosAtuais.length;
  contadorBaloes.textContent = total === 1 ? "1 memória" : total + " memórias";

  // Limpa o contêiner antes de desenhar o balão atual
  containerBalao.innerHTML = "";

  // Se não houver nenhum registro (ou nenhum na data filtrada)
if (total === 0) {
const balaoVazio = document.createElement("div");
balaoVazio.className = "balao-flutuante";
balaoVazio.style.textAlign = "center";
const tituloVazio = document.createElement("h3");
tituloVazio.textContent = "Nenhuma memória encontrada por aqui";
const textoVazio = document.createElement("p");
textoVazio.className = "balao-texto";
textoVazio.style.marginTop = "8px";
textoVazio.textContent = "Escreva um novo registro acima ou escolha outra data no calendário.";
balaoVazio.appendChild(tituloVazio);
balaoVazio.appendChild(textoVazio);
containerBalao.appendChild(balaoVazio);
btnAnterior.disabled = true;
btnProximo.disabled = true;
return;
}
// Atualiza o estado das setas de rolagem (desativa quando chega na primeira ou última memória)
btnAnterior.disabled = indiceBalaoAtual === 0;
btnProximo.disabled = indiceBalaoAtual === total - 1;
// Pega o registro correspondente ao índice atual
const item = registrosAtuais[indiceBalaoAtual];
const dataFormatada = new Date(item.dataCriacao).toLocaleString("pt-BR");
// Cria o elemento  do balão flutuante
const artigo = document.createElement("article");
artigo.className = "balao-flutuante";
// Cria o topo do balão com título e botão excluir
const topo = document.createElement("div");
topo.className = "balao-topo";
const tituloEl = document.createElement("h3");
tituloEl.textContent = item.titulo;
const btnExcluir = document.createElement("button");
btnExcluir.className = "btn-excluir";
btnExcluir.textContent = "Excluir";
btnExcluir.addEventListener("click", function () {
excluirRegistro(item.id);
});
topo.appendChild(tituloEl);
topo.appendChild(btnExcluir);
artigo.appendChild(topo);
// Cria a linha de data e contador do balão
const spanData = document.createElement("span");
spanData.className = "balao-data";
spanData.textContent = dataFormatada + " • Balão " + (indiceBalaoAtual + 1) + " de " + total;
artigo.appendChild(spanData);
// Se o registro tiver foto salva, cria o elemento 
if (item.caminhoFoto) {
const imgEl = document.createElement("img");
imgEl.src = item.caminhoFoto;
imgEl.alt = "Foto do dia: " + item.titulo;
artigo.appendChild(imgEl);
}
// Cria o parágrafo com o texto descritivo do dia
const textoEl = document.createElement("p");
textoEl.className = "balao-texto";
textoEl.textContent = item.texto;
artigo.appendChild(textoEl);
// Insere o balão montado na tela
containerBalao.appendChild(artigo);
}
// Eventos das setas ◀ e ▶ para navegar entre os balões
btnAnterior.addEventListener("click", function () {
if (indiceBalaoAtual > 0) {
indiceBalaoAtual--;
renderizarBalaoAtual();
}
});
btnProximo.addEventListener("click", function () {
if (indiceBalaoAtual < registrosAtuais.length - 1) {
indiceBalaoAtual++;
renderizarBalaoAtual();
}
});
// Eventos do filtro por data
filtroData.addEventListener("change", function () {
carregarRegistros();
});
btnLimparFiltro.addEventListener("click", function () {
filtroData.value = "";
carregarRegistros();
});
// Salvar novo registro (texto + foto)
formDiario.addEventListener("submit", async function (evento) {
evento.preventDefault();
statusTexto.textContent = "Salvando balão de memória...";
const dadosFormulario = new FormData(formDiario);
const resposta = await fetch("/api/diario", {
method: "POST",
body: dadosFormulario
});
if (resposta.ok) {
formDiario.reset();
painelSugestoes.classList.add("oculto");
caixaPreview.classList.add("oculto");
statusTexto.textContent = "Memória salva com sucesso!";
await carregarRegistros();
} else {
statusTexto.textContent = "Erro ao salvar a memória.";
}
});
// Excluir registro passando o ID por concatenação simples
async function excluirRegistro(id) {
if (!confirm("Deseja realmente excluir este balão de memória?")) return;
const resposta = await fetch("/api/diario/" + id, { method: "DELETE" });
if (resposta.ok) {
await carregarRegistros();
}
}
// =========================================================================
// 5. CORRETOR DE VOCABULÁRIO E ORTOGRAFIA (API LANGUAGETOOL PT-BR)
// =========================================================================
const btnCorrigir = document.getElementById("btn-corrigir");
const statusCorretor = document.getElementById("status-corretor");
const painelSugestoes = document.getElementById("painel-sugestoes");
const campoTitulo = document.getElementById("titulo");
const campoTexto = document.getElementById("texto");

// Função que consulta o backend C# (/api/corrigir) para revisar um campo de texto
async function verificarCampoTexto(elementoInput, nomeCampo) {
  const conteudo = elementoInput.value;
  if (!conteudo.trim()) return 0;

  // Envia o texto em JSON para a rota criada no Program.cs
  const resposta = await fetch("/api/corrigir", {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ texto: conteudo })
  });

  if (!resposta.ok) {
    throw new Error("Falha HTTP " + resposta.status);
  }

  const dados = await resposta.json();
  const erros = dados.matches || [];

  // Percorre cada erro gramatical ou ortográfico encontrado no texto
  erros.forEach(function (erro) {
    // Extrai a palavra exata que está errada usando a posição (offset e length)
    const palavraErrada = conteudo.substring(erro.offset, erro.offset + erro.length);

    // Cria o cartão visual explicando o erro
    const caixaErro = document.createElement("div");
    caixaErro.className = "item-erro";

    const tituloErro = document.createElement("p");
    tituloErro.textContent = "[" + nomeCampo + "] \"" + palavraErrada + "\": " + erro.message;
    caixaErro.appendChild(tituloErro);

    // Cria os botões com as até 4 melhores sugestões de correção
    if (erro.replacements && erro.replacements.length > 0) {
      const grupoBotoes = document.createElement("div");
      grupoBotoes.className = "lista-botoes-sugestao";

      erro.replacements.slice(0, 4).forEach(function (sugestao) {
        const btnAplicar = document.createElement("button");
        btnAplicar.type = "button";
        btnAplicar.className = "btn-sugestao";
        btnAplicar.textContent = "Trocar por: " + sugestao.value;

        // Ao clicar na sugestão, substitui a palavra errada direto no campo e revalida
        btnAplicar.addEventListener("click", function () {
          elementoInput.value = elementoInput.value.replace(palavraErrada, sugestao.value);
          btnCorrigir.click();
        });

        grupoBotoes.appendChild(btnAplicar);
      });

      caixaErro.appendChild(grupoBotoes);
    }

    painelSugestoes.appendChild(caixaErro);
  });

  return erros.length;
}


// Aciona a verificação ao clicar no botão "Verificar Ortografia"
btnCorrigir.addEventListener("click", async function () {
  if (!campoTitulo.value.trim() && !campoTexto.value.trim()) {
    statusCorretor.textContent = "Digite um título ou texto antes de verificar.";
    return;
  }

  statusCorretor.textContent = "Analisando ortografia e gramática...";
  painelSugestoes.innerHTML = "";
  painelSugestoes.classList.add("oculto");

  try {
    // Verifica primeiro o título e depois o texto principal do diário
    const errosTitulo = await verificarCampoTexto(campoTitulo, "Título");
    const errosTexto = await verificarCampoTexto(campoTexto, "Texto");
    const totalErros = errosTitulo + errosTexto;

    if (totalErros === 0) {
      statusCorretor.textContent = "Nenhum erro encontrado! Texto revisado.";
      painelSugestoes.classList.add("oculto");
    } else {
      statusCorretor.textContent = "Encontrado(s) " + totalErros + " ponto(s) de atenção:";
      painelSugestoes.classList.remove("oculto");
    }
  } catch (erro) {
    statusCorretor.textContent = "Não foi possível conectar ao corretor online.";
  }
});

// Inicia verificando se o usuário já está logado
verificarSessao();