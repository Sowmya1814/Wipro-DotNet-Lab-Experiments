
import streamlit as st
from rag_engine import RAGEngine

st.set_page_config(
    page_title="HR Policy RAG Chatbot",
    page_icon="🤖",
    layout="wide"
)

st.title("HR Policy RAG Chatbot")

st.caption(
    "Document-grounded question answering using "
    "FAISS, Sentence Transformers and Ollama"
)


@st.cache_resource
def load_engine():
    return RAGEngine()


with st.spinner("Loading knowledge base..."):
    engine = load_engine()


with st.sidebar:

    st.header("Knowledge Base")

    st.success("HR Policy Documents Loaded")

    sources = sorted({
        chunk["source"]
        for chunk in engine.chunks
    })

    for source in sources:
        st.write("📄", source)

    st.metric(
        "Indexed Document Chunks",
        len(engine.chunks)
    )

    st.divider()

    st.write("**LLM:** Llama 3.2 3B")
    st.write("**Vector Database:** FAISS")
    st.write("**Embeddings:** MiniLM")


question = st.text_input(
    "Ask an HR policy question",
    placeholder="How many annual leave days are allowed?"
)

compare = st.checkbox(
    "Compare RAG vs Without RAG",
    value=True
)

if st.button("Generate Answer", type="primary"):

    if not question.strip():
        st.warning("Please enter a question.")

    else:

        try:

            with st.spinner("Retrieving and generating answer..."):

                answer, sources = engine.answer_with_rag(
                    question
                )

                if compare:
                    general_answer = engine.answer_without_rag(
                        question
                    )

            if compare:

                col1, col2 = st.columns(2)

                with col1:
                    st.subheader("With RAG")
                    st.write(answer)

                with col2:
                    st.subheader("Without RAG")
                    st.write(general_answer)

            else:
                st.subheader("Document-Based Answer")
                st.write(answer)

            st.divider()

            st.subheader("Retrieved Sources")

            for i, source in enumerate(sources, start=1):

                with st.expander(
                    f"[{i}] {source['source']}"
                ):

                    st.write(source["text"])

                    st.caption(
                        f"Similarity score: "
                        f"{source['score']:.4f}"
                    )

        except Exception as error:

            st.error(f"Error: {error}")
            st.info(
                "Ensure Ollama is running and "
                "llama3.2:3b is downloaded."
            )
