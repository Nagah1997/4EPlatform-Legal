namespace _4EPlatform.Application.Ingration.AI.Helper
{
    public static class RequestSnapshot
    {

        public static Dictionary<string, object?> Build(
           Dictionary<string, string?> fields,
           List<CaseHistoryAttachment> attachments)
        {
            var snapshot = new Dictionary<string, object?>();

            void Add(string key, string? value)
            {
                if (string.IsNullOrWhiteSpace(value))
                    return;

                if (!snapshot.TryGetValue(key, out var existing))
                {
                    snapshot[key] = value;
                    return;
                }

                if (existing is List<string> list)
                    list.Add(value);
                else
                    snapshot[key] = new List<string> { (string)existing!, value };
            }

            foreach (var field in fields)
                Add(field.Key, field.Value);

            if (attachments.Count > 0)
                snapshot["attachments"] = attachments
                    .Select(a => new { field = a.FieldName, name = a.Name, path = a.Path })
                    .ToList();

            return snapshot;
        }
    }
}
