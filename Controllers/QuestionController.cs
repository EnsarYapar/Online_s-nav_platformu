using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Online_sınav_platformu.Models;
using Online_sınav_platformu.Repositories;
using Online_sınav_platformu.ViewModels;

namespace Online_sınav_platformu.Controllers
{
    [Authorize(Roles = "Admin")]
    public class QuestionController : Controller
    {
        private readonly QuestionRepository _questionRepository;
        private readonly ExamRepository _examRepository;
        private readonly IMapper _mapper;

        public QuestionController(
            QuestionRepository questionRepository,
            ExamRepository examRepository,
            IMapper mapper)
        {
            _questionRepository = questionRepository;
            _examRepository = examRepository;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            var exams = await _examRepository.GetAllAsync();
            ViewBag.Exams = exams.Select(e => new SelectListItem
            {
                Text = e.Title,
                Value = e.Id.ToString()
            }).ToList();

            return View();
        }

        public async Task<IActionResult> ListAjax(int? examId)
        {
            var questions = await _questionRepository.GetAllWithExamAsync(examId);
            var questionModels = _mapper.Map<List<QuestionModel>>(questions);
            return Json(questionModels);
        }

        public async Task<IActionResult> GetByIdAjax(int id)
        {
            var question = await _questionRepository.GetByIdAsync(id);
            if (question == null)
            {
                return Json(null);
            }
            var questionModel = _mapper.Map<QuestionModel>(question);
            return Json(questionModel);
        }

        [HttpPost]
        public async Task<IActionResult> AddUpdateAjax(QuestionModel model)
        {
            var resultModel = new ResultModel();

            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .Where(m => !string.IsNullOrWhiteSpace(m));
                resultModel.Status = false;
                resultModel.Message = string.Join(" ", errors);
                return Json(resultModel);
            }

            if (model.Id == 0)
            {
                var now = DateTime.Now;
                var question = new Question
                {
                    ExamId = model.ExamId,
                    QuestionText = model.QuestionText,
                    OptionA = model.OptionA,
                    OptionB = model.OptionB,
                    OptionC = model.OptionC,
                    OptionD = model.OptionD,
                    CorrectOption = model.CorrectOption,
                    Points = model.Points,
                    IsActive = model.IsActive,
                    Created = now,
                    Updated = now
                };

                await _questionRepository.AddAsync(question);
                resultModel.Status = true;
                resultModel.Message = "Soru Eklendi";
            }
            else
            {
                var question = await _questionRepository.GetByIdAsync(model.Id);
                if (question == null)
                {
                    resultModel.Status = false;
                    resultModel.Message = "Kayıt Bulunamadı!";
                    return Json(resultModel);
                }

                question.ExamId = model.ExamId;
                question.QuestionText = model.QuestionText;
                question.OptionA = model.OptionA;
                question.OptionB = model.OptionB;
                question.OptionC = model.OptionC;
                question.OptionD = model.OptionD;
                question.CorrectOption = model.CorrectOption;
                question.Points = model.Points;
                question.IsActive = model.IsActive;
                question.Updated = DateTime.Now;

                await _questionRepository.UpdateAsync(question);
                resultModel.Status = true;
                resultModel.Message = "Soru Düzenlendi";
            }

            return Json(resultModel);
        }

        public async Task<IActionResult> DeleteAjax(int id)
        {
            var resultModel = new ResultModel();
            var question = await _questionRepository.GetByIdAsync(id);
            if (question == null)
            {
                resultModel.Status = false;
                resultModel.Message = "Kayıt Bulunamadı!";
                return Json(resultModel);
            }

            await _questionRepository.DeleteAsync(id);
            resultModel.Status = true;
            resultModel.Message = "Soru Silindi";
            return Json(resultModel);
        }
    }
}
