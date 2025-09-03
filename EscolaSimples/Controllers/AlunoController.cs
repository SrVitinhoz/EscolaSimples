using Microsoft.AspNetCore.Mvc;
using EscolaSimples.Models;

namespace EscolaSimples.Controllers;

public class AlunoController : Controller
{
    // GET
    [HttpGet]
    public IActionResult Criar()
    {
        return View();
    }

    // POST: Recebe os dados do formulário
    [HttpPost]
    public IActionResult Criar(Aluno aluno)
    {
        if (ModelState.IsValid)
        {
            return Content($"Aluno '{aluno.Nome}' com matrícula '{aluno.Matricula}' recebido com sucesso!");
        }

        // Se houver erro de validação, volta pro formulário
        return View(aluno);
    }
}