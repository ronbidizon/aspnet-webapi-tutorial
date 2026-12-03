using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Data;
using api.Models;
using Microsoft.EntityFrameworkCore;

namespace api.Repository
{
    public class CommentRepository : Interfaces.ICommentRepository
    {
        private readonly ApplicationDB_context _context;

        public CommentRepository(ApplicationDB_context context)
        {
            _context = context;
        }

        public async Task<Comment> CreateAsync(Comment commentModel)
        {
            var created = await _context.Comments
                .FromSqlRaw(
                    "CALL sp_CreateComment({0}, {1}, {2}, {3})",
                    commentModel.Title,
                    commentModel.Content,
                    commentModel.StockId,
                    commentModel.AppUserId)
                .ToListAsync();

            var result = created.FirstOrDefault();
            if (result != null)
            {
                commentModel.Id = result.Id;
                commentModel.CreatedOn = result.CreatedOn;
                return result;
            }

            return commentModel;
        }

        public async Task<Comment?> DeleteAsync(int id)
        {
            var existing = await GetByIdAsync(id);
            if (existing == null)
            {
                return null;
            }

            await _context.Database.ExecuteSqlRawAsync("CALL sp_DeleteComment({0})", id);
            return existing;
        }

        public async Task<List<Comment>> GetAllAsync()
        {
            return await _context.Comments
                .FromSqlRaw("CALL sp_GetAllComments()")
                .ToListAsync();
        }

        public async Task<Comment?> GetByIdAsync(int id)
        {
            var comments = await _context.Comments
                .FromSqlRaw("CALL sp_GetCommentById({0})", id)
                .ToListAsync();

            return comments.FirstOrDefault();
        }

        public async Task<Comment?> UpdateAsync(int id, Comment commentModel)
        {
            var updated = await _context.Comments
                .FromSqlRaw(
                    "CALL sp_UpdateComment({0}, {1}, {2})",
                    id,
                    commentModel.Title,
                    commentModel.Content)
                .ToListAsync();

            return updated.FirstOrDefault();
        }
    }
}