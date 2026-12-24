using AutoMapper;
using Core;
using Core.Datatables;
using Core.Service;
using GestaoGrupoMusicalWeb.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Net;

namespace GestaoGrupoMusicalWeb.Controllers
{
    [Authorize(Roles = "ADMINISTRADOR GRUPO, COLABORADOR")]
    public class PessoaController : BaseController
    {
        private readonly IPessoaService _pessoaService;
        private readonly IMapper _mapper;
        private readonly IGrupoMusicalService _grupoMusical;
        private readonly IManequimService _manequim;

        private readonly UserManager<UsuarioIdentity> _userManager;

        public PessoaController (
            IPessoaService pessoaService, 
            IMapper mapper, 
            IGrupoMusicalService grupoMusical, 
            IManequimService manequim, 
            UserManager<UsuarioIdentity> userManager,
            ILogger<BaseController> logger)
                : base(logger)
        {
            _pessoaService = pessoaService;
            _mapper = mapper;
            _grupoMusical = grupoMusical;
            _manequim = manequim;
            _userManager = userManager;
        }

        // GET: PessoaController
        public async Task<ActionResult> Index()
        {
            var listaPessoasDTO = await _pessoaService.GetAllAssociadoDTOByGroup(User.Identity.Name);

            return View(listaPessoasDTO);
        }


        [HttpPost]

        public async Task<ActionResult> GetDataPage(DatatableRequest request)
        {
            var response = await _pessoaService.GetDataPage(request, User.Identity.Name);
            return Json(response);
        }

        // GET: PessoaController/Details/5
        public ActionResult Details(int id)
        {
            var pessoa = _pessoaService.Get(id);
            PessoaViewModel pessoaModel = _mapper.Map<PessoaViewModel>(pessoa);

            return View(pessoaModel);
        }

        // GET: PessoaController/DetailsAssociado/5
        public ActionResult DetailsAssociado(int id)
        {
            var pessoa = _pessoaService.Get(id);
            PessoaViewModel pessoaModel = _mapper.Map<PessoaViewModel>(pessoa);

            return View("DetailsAssociado", pessoaModel);
        }

        // GET: PessoaController/Create
        public ActionResult Create()
        {
            PessoaViewModel pessoaViewModel = new PessoaViewModel();

            IEnumerable<Papelgrupo> listaPapelGrupo = _pessoaService.GetAllPapelGrupo();
            IEnumerable<Grupomusical> listaGrupoMusical = _grupoMusical.GetAll();
            IEnumerable<Manequim> listaManequim = _manequim.GetAll();

            pessoaViewModel.ListaManequim = new SelectList(listaManequim, "Id", "Tamanho", null);

            return View(pessoaViewModel);
        }

        // POST: PessoaController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(PessoaViewModel pessoaViewModel)
        {
            String mensagem = String.Empty;
            IEnumerable<Manequim> listaManequim = _manequim.GetAll();

            ExigirDataEntrada(pessoaViewModel);

            if (await _pessoaService.AssociadoExist(pessoaViewModel.Email))
            {
                mensagem = "<b>Alerta!</b> Email já está em uso";
                Notificar(mensagem, Notifica.Alerta);
                pessoaViewModel.ListaManequim = new SelectList(listaManequim, "Id", "Tamanho", null);
                return View("Create", pessoaViewModel);
            }

            if (ModelState.IsValid)
            {
                var colaborador = await _pessoaService.GetByCpf(User.Identity?.Name);
                if (colaborador == null)
                {
                    return RedirectToAction("Sair", "Identity");
                }
                var pessoaModel = _mapper.Map<Pessoa>(pessoaViewModel);
                pessoaModel.IdPapelGrupo = 1;
                pessoaModel.IdGrupoMusical = colaborador.IdGrupoMusical;

                switch (await _pessoaService.AddAssociadoAsync(pessoaModel))
                {
                    case HttpStatusCode.OK:
                        switch (await RequestPasswordReset(_userManager, pessoaModel.Email, pessoaModel.Nome))
                        {
                            case HttpStatusCode.OK:
                                mensagem = "<b>Sucesso</b>! Associado cadastrado e enviado email para redefinição de senha.";
                                Notificar(mensagem, Notifica.Sucesso);
                                break;
                            default:
                                mensagem = "<b>Alerta</b>! Associado cadastrado, mas não foi possível enviar o email para redefinição de senha.";
                                Notificar(mensagem, Notifica.Alerta);
                                break;
                        }
                        return RedirectToAction(nameof(Index));

                    case HttpStatusCode.InternalServerError:
                        mensagem = "<b>Erro</b> ! Desculpe, ocorreu um erro durante o <b>Cadastro</b> do associado.";
                        Notificar(mensagem , Notifica.Erro);
                        break;

                    case HttpStatusCode.BadRequest:
                        mensagem = "<b>Alerta</b> ! Não foi possível cadastrar, a data de entrada não pode ser futura.";
                        Notificar(mensagem, Notifica.Alerta);
                        break;

                    case HttpStatusCode.NotAcceptable:
                        mensagem = "<b>Alerta</b> ! Não foi possível cadastrar, a data de nascimento não pode ser futura e a idade deve ser menor que 120 anos.";
                        Notificar(mensagem, Notifica.Alerta);
                        break;

                    case HttpStatusCode.Conflict:
                        mensagem = "Ocorreu um <b>Erro</b> durante a liberação de acesso ao <b>Associado</b>.";
                        Notificar(mensagem, Notifica.Erro);
                        break;

                    default:
                        mensagem = "Ocorreu um <b>Erro</b> durante o cadastro.";
                        Notificar(mensagem, Notifica.Erro);
                        break;
                }

            }

            pessoaViewModel.ListaManequim = new SelectList(listaManequim, "Id", "Tamanho", null);
            return View("Create", pessoaViewModel);
        }

        /// <summary>
        /// A data de entrada é obrigatória no cadastro e na edição de associados.
        /// </summary>
        private void ExigirDataEntrada(PessoaViewModel pessoaViewModel)
        {
            if (pessoaViewModel.DataEntrada == null)
            {
                ModelState.AddModelError(nameof(PessoaViewModel.DataEntrada), "O campo Data de entrada é obrigatório.");
            }
        }

        // GET: PessoaController/Edit/5
        public ActionResult Edit(int id)
        {
            var pessoa = _pessoaService.Get(id);
            var pessoaViewModel = _mapper.Map<PessoaViewModel>(pessoa);

            IEnumerable<Manequim> listaManequim = _manequim.GetAll();

            pessoaViewModel.ListaManequim = new SelectList(listaManequim, "Id", "Tamanho", pessoaViewModel.IdManequim);



            return View(pessoaViewModel);
        }

        // POST: PessoaController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, PessoaViewModel pessoaViewModel)
        {
            ExigirDataEntrada(pessoaViewModel);

            var cpf = _pessoaService.GetCPFExistente(id,pessoaViewModel.Cpf);

            if (cpf)
            {
                ModelState.Remove("Cpf");
            }

            if (ModelState.IsValid)
            {
                var pessoa = _mapper.Map<Pessoa>(pessoaViewModel);
                String mensagem = String.Empty;
                switch (await _pessoaService.Edit(pessoa))
                {
                    case HttpStatusCode.OK:
                        Notificar("Associado <b>Editado</b> com <b>Sucesso</b>", Notifica.Sucesso);
                        return RedirectToAction(nameof(Index));
                    case HttpStatusCode.NotFound:
                        Notificar("<b>Alerta</b> ! Associado não encontrado.", Notifica.Alerta);
                        break;
                    case HttpStatusCode.Conflict:
                        Notificar("<b>Alerta</b> ! O CPF do associado não pode ser alterado.", Notifica.Alerta);
                        break;
                    case HttpStatusCode.BadRequest:
                        mensagem = "<b>Alerta</b> ! Não foi possível editar, a data de entrada não pode ser futura.";
                        Notificar(mensagem, Notifica.Alerta);
                        break;
                    case HttpStatusCode.NotAcceptable:
                        mensagem = "<b>Alerta</b> ! Não foi possível editar, a data de nascimento não pode ser futura e a idade deve ser menor que 120 anos.";
                        Notificar(mensagem, Notifica.Alerta);
                        break;
                    default:
                        Notificar("<b>Erro</b> ! Desculpe, ocorreu um erro durante o <b>Editar</b> do associado.", Notifica.Erro);
                        break;
                }
            }

            IEnumerable<Manequim> listaManequim = _manequim.GetAll();
            pessoaViewModel.ListaManequim = new SelectList(listaManequim, "Id", "Tamanho", pessoaViewModel.IdManequim);
            return View("Edit", pessoaViewModel);
        }

        // GET: PessoaController/Delete/5
        public ActionResult Delete(int id)
        {
            var pessoa = _pessoaService.Get(id);
            var pessoaViewModel = _mapper.Map<PessoaViewModel>(pessoa);

            return View(pessoaViewModel);
        }

        // POST: PessoaController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, PessoaViewModel pessoaViewModel)
        {
            return RedirectToAction(nameof(Index));
        }

        public ActionResult RemoveAssociado(int id)
        {
            var pessoa = _pessoaService.Get(id);
            var pessoaViewModel = _mapper.Map<PessoaViewModel>(pessoa);
            return View(pessoaViewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> RemoveAssociado(int id, PessoaViewModel pessoaViewModel)
        {
            var pessoassociada = _pessoaService.Get(id);
            String mensagem = String.Empty;
            switch (await _pessoaService.RemoverAssociado(pessoassociada, pessoaViewModel.MotivoSaida)){
                case HttpStatusCode.OK:
                    mensagem = "Associado <b>Excluído</b> com <b>Sucesso</b>";
                    Notificar(mensagem, Notifica.Sucesso);
                    return RedirectToAction(nameof(Index));
                case HttpStatusCode.InternalServerError:
                    mensagem = "<b>Erro</b> ! erro ao <b>Excluir</b> um associado.";
                    Notificar(mensagem, Notifica.Erro);
                    return RedirectToAction("Delete", pessoassociada);

            }
            return RedirectToAction(nameof(Index));
        }

    }
}
