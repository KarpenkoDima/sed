namespace Sed.Domain.Documents;

public enum DocumentKind { Hr=1, Accounting =2 }

public class Document
{
   public Guid Id { get; private set; } = Guid.NewGuid();
   public string Title { get; private set; } = "";
   public DocumentKind Kind { get; private set; }

   /*-- Descriptin downloded file: name, type (sample^ application/pdf) and size.  --*/
   public string OriginalFileName { get; private set; } = "";
   public string ContentType { get; private set; } = "";
   public long SizeBytes { get; private set; }

   // This name with the file has been saved in the storage. We get it from id - guid.
   // Then two files with same names 'order.pdf' dont overwriting other.
   public string StorageKey {get; private set; } = "";

   public DateTimeOffset CreatedAt { get; private set; }
   public string CreatedBy  { get; private set; } = "";
   
   private Document(){} // EFCore

   // Now, the method Craete gets 'id' and generates name for file form it.
   public static Document Create(
		string title, 
		DocumentKind kind, 
		string originalFileName,
		string contentType,
		long sizeBytes,
		string createdBy, 
		DateTimeOffset now)
   {
	if(string.IsNullOrWhiteSpace(title))
	{
	   throw new ArgumentException("Title is required", nameof(title));
	}
	if(string.IsNullOrWhiteSpace(originalFileName))
	{
	   throw new ArgumentException("File Name must not empty.", nameof(originalFileName));
	}

	var id = Guid.NewGuid();
	return new Document
	{
	   Id = id,
	   Title = title.Trim(),
	   Kind = kind,
	   OriginalFileName = originalFileName,
	   ContentType = contentType,
	   SizeBytes = sizeBytes,
	   StorageKey = $"{id:N}",
	   CreatedBy = createdBy,
	   CreatedAt = now
	};
   }
}
