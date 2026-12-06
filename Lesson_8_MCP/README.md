# חיפוש בתיעוד עם סוכן ושרת MCP של OpenAI

פותחים את `SK.sln` ב־Visual Studio 2026, לוחצים בלחצן הימני על `Lesson_8_MCP` ובוחרים **Set as Startup Project**. ליד החץ הירוק בוחרים **GPT** או **Claude** ולוחצים **F5**. אפשר להקיש Enter כדי להריץ את שאלת הדוגמה, או לשאול ״איך מציגים תשובת Responses בהדרגה ב־C#? צרף קישור לתיעוד״.

- **GPT** משתמש ב־Responses API ובמפתח `OPENAI_API_KEY`.
- **Claude** משתמש ב־Messages API ובמפתח `ANTHROPIC_API_KEY`.

שתי הגרסאות מעבירות למודל אותה שאלה, את כתובת שרת התיעוד של OpenAI ואת שם כלי החיפוש המותר, `search_openai_docs`. ספק המודל מטפל בגילוי הכלי, בהפעלתו ובקבלת התוצאות. החלון מציג את שם הכלי שהופעל ואת התשובה עם המקור. שרת התיעוד פתוח לקריאה ללא מפתח נוסף. השימוש במודל כפוף לתמחור הספק. [OpenAI Docs MCP](https://developers.openai.com/api/docs/guides/tools-connectors-mcp) · [Claude MCP connector](https://platform.claude.com/docs/en/agents-and-tools/mcp-connector)
