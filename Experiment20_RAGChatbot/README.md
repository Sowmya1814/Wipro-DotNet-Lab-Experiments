
# Experiment 20 – Retrieval-Augmented Generation Chatbot

## Aim

To develop a document-based RAG chatbot that generates
grounded answers with source citations and compares
responses with and without document retrieval.

## Technologies Used

- Python 3.11
- Streamlit
- Ollama
- Llama 3.2 3B
- Sentence Transformers (all-MiniLM-L6-v2)
- FAISS
- PyPDF
- Requests

## Knowledge Base

The chatbot uses four sample HR policy documents:

- Leave Policy
- Work From Home Policy
- Employee Benefits
- Travel Reimbursement

## Implementation

1. Created sample HR policy documents.
2. Extracted text from documents.
3. Divided documents into 26 text chunks.
4. Generated normalized sentence embeddings.
5. Indexed embeddings using FAISS.
6. Retrieved relevant chunks using similarity search.
7. Generated grounded answers using Ollama.
8. Displayed source citations and retrieved context.
9. Implemented RAG vs Without RAG comparison.
10. Developed an interactive Streamlit interface.

## Execution

Install dependencies:

    python -m pip install -r requirements.txt

Download the language model:

    ollama pull llama3.2:3b

Run the application:

    python -m streamlit run app.py

Open http://localhost:8501 in the browser.

## Sample Result

Question:
How many annual leave days are allowed?

With RAG:
Employees are entitled to 18 days of paid annual
leave per year, with a supporting source citation.

Without RAG:
The model acknowledges that it does not have access
to company-specific policy information.

Source:
Leave_Policy.txt

## Conclusion

Successfully developed a local RAG chatbot that
retrieves relevant information from HR policy documents
and generates document-grounded answers with citations.

The comparison demonstrates how document retrieval
helps provide accurate company-specific information
that is unavailable to the standalone language model.
