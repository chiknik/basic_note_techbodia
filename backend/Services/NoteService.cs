using backend.Models;
using backend.Models.DTOs;
using backend.Repositories;

namespace backend.Services;

public class NoteService
{
    private readonly NoteRepository _noteRepository;

    public NoteService(NoteRepository noteRepository)
    {
        _noteRepository = noteRepository;
    }

    public async Task<IEnumerable<NoteResponse>> GetAllAsync(int userId, string? search, string? sortBy, string? sortOrder)
    {
        var notes = await _noteRepository.GetAllByUserIdAsync(userId, search, sortBy, sortOrder);
        return notes.Select(MapToResponse);
    }

    public async Task<NoteResponse?> GetByIdAsync(int id, int userId)
    {
        var note = await _noteRepository.GetByIdAsync(id, userId);
        return note == null ? null : MapToResponse(note);
    }

    public async Task<NoteResponse> CreateAsync(NoteRequest request, int userId)
    {
        var note = new Note
        {
            Title = request.Title,
            Content = request.Content,
            UserId = userId
        };

        var id = await _noteRepository.CreateAsync(note);
        var created = await _noteRepository.GetByIdAsync(id, userId);
        return MapToResponse(created!);
    }

    public async Task<NoteResponse?> UpdateAsync(int id, NoteRequest request, int userId)
    {
        var existing = await _noteRepository.GetByIdAsync(id, userId);
        if (existing == null) return null;

        existing.Title = request.Title;
        existing.Content = request.Content;

        await _noteRepository.UpdateAsync(existing);
        var updated = await _noteRepository.GetByIdAsync(id, userId);
        return MapToResponse(updated!);
    }

    public async Task<bool> DeleteAsync(int id, int userId)
    {
        return await _noteRepository.DeleteAsync(id, userId);
    }

    private static NoteResponse MapToResponse(Note note) => new()
    {
        Id = note.Id,
        Title = note.Title,
        Content = note.Content,
        CreatedAt = note.CreatedAt,
        UpdatedAt = note.UpdatedAt
    };
}
