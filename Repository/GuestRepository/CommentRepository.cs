using BookingApp.Model.GuestModel;
using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Repository.GuestRepository
{
    internal class CommentRepository
    {
        private const string FilePath = "../../../Resources/Data/comments.csv";
        private readonly Serializer<Comment> _serializer;
        private List<Comment> _comments;

        public CommentRepository()
        {
            _serializer = new Serializer<Comment>();
            _comments = File.Exists(FilePath)
                ? _serializer.FromCSV(FilePath)
                : new List<Comment>();
        }

        public List<Comment> GetAll()
        {
            return _comments;
        }

        public void Add(Comment comment)
        {
            comment.Id = NextId();
            _comments.Add(comment);
            Save();
        }

        public void Save()
        {
            _serializer.ToCSV(FilePath, _comments);
        }

        public int NextId()
        {
            return _comments.Count == 0 ? 1 : _comments.Max(r => r.Id) + 1;
        }

        public void Delete(Comment comment)
        {
            _comments.Remove(comment);
            Save();
        }

        public void Update(Comment comment)
        {
            var existing = _comments.FirstOrDefault(r => r.Id == comment.Id);
            if (existing != null)
            {
                existing.Forum = comment.Forum;
                existing.AuthorId = comment.AuthorId;
                existing.Text = comment.Text;
                existing.CreatedAt = comment.CreatedAt;
                existing.IsMarkedGuest = comment.IsMarkedGuest;
                existing.IsMarkedOwner = comment.IsMarkedOwner;

                Save();
            }
        }


        public Comment GetById(int id)
        {
            return _comments.FirstOrDefault(r => r.Id == id);
        }

        public void ReportComment(int commentId)
        {
            var comment = GetById(commentId);
            if (comment != null)
            {
                comment.ReportCount++;
                Save();
            }
        }
    }
}
