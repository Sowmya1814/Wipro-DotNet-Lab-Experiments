
from pathlib import Path
import numpy as np
import faiss
import requests
from sentence_transformers import SentenceTransformer
from pypdf import PdfReader

BASE_DIR = Path(__file__).resolve().parent
DOCUMENT_DIR = BASE_DIR / "Documents"

OLLAMA_URL = "http://localhost:11434/api/generate"
MODEL_NAME = "llama3.2:3b"


class RAGEngine:

    def __init__(self):
        self.embedding_model = SentenceTransformer(
            "all-MiniLM-L6-v2"
        )
        self.chunks = []
        self.index = None

        self.load_documents()
        self.build_index()

    def load_documents(self):

        for file in sorted(DOCUMENT_DIR.iterdir()):

            if file.suffix.lower() == ".txt":
                text = file.read_text(encoding="utf-8")

            elif file.suffix.lower() == ".pdf":
                reader = PdfReader(file)
                text = "\n".join(
                    page.extract_text() or ""
                    for page in reader.pages
                )

            else:
                continue

            paragraphs = text.split("\n\n")

            for paragraph in paragraphs:

                paragraph = paragraph.strip()

                if paragraph:
                    self.chunks.append({
                        "text": paragraph,
                        "source": file.name
                    })

        if not self.chunks:
            raise ValueError("No documents found.")

    def build_index(self):

        texts = [
            chunk["text"]
            for chunk in self.chunks
        ]

        embeddings = self.embedding_model.encode(
            texts,
            normalize_embeddings=True
        )

        embeddings = np.asarray(
            embeddings,
            dtype="float32"
        )

        dimension = embeddings.shape[1]

        self.index = faiss.IndexFlatIP(dimension)
        self.index.add(embeddings)

    def retrieve(self, question, top_k=4):

        query_embedding = self.embedding_model.encode(
            [question],
            normalize_embeddings=True
        )

        query_embedding = np.asarray(
            query_embedding,
            dtype="float32"
        )

        scores, indices = self.index.search(
            query_embedding,
            min(top_k, len(self.chunks))
        )

        results = []

        for score, index in zip(scores[0], indices[0]):

            if index >= 0:
                chunk = self.chunks[index]

                results.append({
                    "text": chunk["text"],
                    "source": chunk["source"],
                    "score": float(score)
                })

        return results

    def generate(self, prompt):

        response = requests.post(
            OLLAMA_URL,
            json={
                "model": MODEL_NAME,
                "prompt": prompt,
                "stream": False,
                "options": {
                    "temperature": 0
                }
            },
            timeout=300
        )

        response.raise_for_status()

        return response.json()["response"]

    def answer_with_rag(self, question):

        retrieved = self.retrieve(question)

        context = "\n\n".join(
            f"[{i + 1}] Source: {item['source']}\n"
            f"{item['text']}"
            for i, item in enumerate(retrieved)
        )

        prompt = f"""
You are an HR policy assistant.

Answer the question using only the supplied context.
Do not invent company policies or numerical values.
If the answer is not available in the context, say:
"The information is not available in the provided documents."

Cite the supporting context using reference numbers
such as [1] or [2].

Context:
{context}

Question:
{question}

Answer:
"""

        answer = self.generate(prompt)

        return answer, retrieved

    def answer_without_rag(self, question):

        prompt = f"""
You are an HR assistant.
Answer the following question using your general knowledge.
You have not been provided with company policy documents.
Acknowledge uncertainty about company-specific policies.

Question: {question}

Answer:
"""

        return self.generate(prompt)
