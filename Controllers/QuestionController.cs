using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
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
        ResultModel resultModel = new ResultModel();

        public QuestionController(QuestionRepository questionRepository, ExamRepository examRepository, IMapper mapper)
        {
            _questionRepository = questionRepository;
            _examRepository = examRepository;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            var exams = await _examRepository.GetAllAsync();
            ViewBag.Exams = exams.Select(e => new SelectListItem()
            {
                Text = e.Title,
                Value = e.Id.ToString()
            }).ToList();

            return View();
        }

        public async Task<IActionResult> ListAjax(int? examId)
        {
            var query = _questionRepository.GetAll().Include(q => q.Exam).AsQueryable();
            if (examId != null && examId > 0)
            {
                query = query.Where(q => q.ExamId == examId.Value);
            }

            var questions = await query.ToListAsync();
            var questionModels = _mapper.Map<List<QuestionModel>>(questions);
            return Json(questionModels);
        }

        public async Task<IActionResult> GetByIdAjax(int id)
        {
            var question = await _questionRepository.GetByIdAsync(id);
            var questionModel = _mapper.Map<QuestionModel>(question);
            return Json(questionModel);
        }

        [HttpPost]
        public async Task<IActionResult> AddUpdateAjax(QuestionModel model)
        {
            if (model.ExamId == 0 || string.IsNullOrWhiteSpace(model.QuestionText) ||
                string.IsNullOrWhiteSpace(model.OptionA) || string.IsNullOrWhiteSpace(model.OptionB) ||
                string.IsNullOrWhiteSpace(model.OptionC) || string.IsNullOrWhiteSpace(model.OptionD))
            {
                resultModel.Status = false;
                resultModel.Message = "Lütfen tüm alanları doldurunuz!";
                return Json(resultModel);
            }

            if (model.Points < 1 || model.Points > 100)
            {
                resultModel.Status = false;
                resultModel.Message = "Puan 1 ile 100 arasında olmalıdır!";
                return Json(resultModel);
            }

            if (model.Id == 0)
            {
                var question = new Question();
                question.ExamId = model.ExamId;
                question.QuestionText = model.QuestionText;
                question.OptionA = model.OptionA;
                question.OptionB = model.OptionB;
                question.OptionC = model.OptionC;
                question.OptionD = model.OptionD;
                question.CorrectOption = model.CorrectOption;
                question.Points = model.Points;
                question.IsActive = model.IsActive;
                question.Created = DateTime.Now;
                question.Updated = DateTime.Now;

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
