using Microsoft.AspNetCore.Mvc;
using System.Linq;
using TaskAppBackend.Data;
using TaskAppBackend.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace TaskAppBackend.Controllers
{
    [ApiController]
    [Route("api/notes")]
    public class NoteController : ControllerBase
    {
        private readonly DatabaseContext _context;
        public NoteController(DatabaseContext context)
        {
            _context = context;
        }
        
        [HttpGet]
        public IActionResult GetNotes([FromQuery] int userId, [FromQuery] DateOnly date)
        {
            var notes = _context.Notes.Where(n => n.UserId == userId && n.Date == date).ToList();
            return Ok(notes);
        }

        [HttpPost]
        public IActionResult CreateNote([FromBody] NoteRequest noteData)
        {
            if (noteData == null)
                return BadRequest(new { success = false, message = "Данные заметки отсутствуют" });

            var user = _context.Users.SingleOrDefault(u => u.UserId == noteData.UserId);
            var newNote = new Note { UserId = noteData.UserId, Title = noteData.Title, Description = noteData.Description, Date = noteData.Date, Theme = noteData.Theme, User = user };
            _context.Notes.Add(newNote);
            _context.SaveChanges();
            return Ok(new { success = true, note = newNote });
        }

        [HttpPut("{id}")]
        public IActionResult UpdateNote(int id, [FromBody] NoteRequest updatedNote)
        {
            var note = _context.Notes.FirstOrDefault(n => n.NoteId == updatedNote.NoteId);
            if (note == null)
                return NotFound(new { success = false, message = "Заметка не найдена" });

            var user = _context.Users.SingleOrDefault(u => u.UserId == updatedNote.UserId);
            note.NoteId = updatedNote.NoteId;
            note.UserId = updatedNote.UserId;
            note.Title = updatedNote.Title;
            note.Description = updatedNote.Description;
            note.Theme = updatedNote.Theme;
            note.Date = updatedNote.Date;
            note.User = user;
            _context.SaveChanges();
            return Ok(new { success = true, note });
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteNote(int id)
        {
            var note = _context.Notes.FirstOrDefault(n => n.NoteId == id);
            if (note == null)
                return NotFound(new { success = false, message = "Задача не найдена." });

            _context.Notes.Remove(note);
            _context.SaveChanges();
            return Ok(new { success = true });
        }
    }

    public class NoteRequest
    {
        public int NoteId { get; set; }
        public int UserId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Theme { get; set; }
        public DateOnly Date { get; set; }
    }
}
