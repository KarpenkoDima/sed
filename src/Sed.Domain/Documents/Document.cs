namespace Sed.Domain.Documents;

public enum DocumentKind { Hr=1, Accounting =2 }

public class Document
{
   public Guid Id { get; private set; } = Guid.NewGuid();
   public string Title { get; private set; } = "";
   public DocumentKind Kind { get; private set; }
   public DateTimeOffset CreatedAt { get; private set; }
   public string CreatedBy  { get; private set; }
   
   private Document(){} // EFCore
   public static Document Create(string title, DocumentKind kind, string createdBy, DateTimeOffset now)
   {
	if(string.IsNullOrWhiteSpace(title))
	{
	   throw new ArgumentException("Title is required", nameof(title));
	}
	return new Document
	{
	   Title = title.Trim(),
	   Kind = kind,
	   CreatedBy = createdBy,
	   CreatedAt = now
	};
   }
}
