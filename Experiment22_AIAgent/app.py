
import streamlit as st
from pathlib import Path
from agent import run_agent

st.set_page_config(
    page_title="HR Assistant AI Agent",
    page_icon="🤖",
    layout="wide"
)

st.title("🤖 HR Assistant AI Agent")

st.caption(
    "Local AI Agent with File Search, "
    "Calculation and Tool Execution"
)

DOCUMENT_DIR = Path(__file__).resolve().parent / "Documents"

# Sidebar
with st.sidebar:

    st.header("Agent Configuration")

    st.success("Local AI Agent")

    st.write("**AI Model:** Llama 3.2 3B")
    st.write("**Platform:** Ollama")
    st.write("**Language:** Python")

    st.divider()

    st.subheader("Available Tools")

    st.write("📂 File Search")
    st.write("🧮 Calculation Tool")

    st.divider()

    st.subheader("Knowledge Base")

    documents = sorted(DOCUMENT_DIR.glob("*.txt"))

    for document in documents:
        st.write("📄 " + document.name)

    st.metric("Total Documents", len(documents))

# Main interface
st.subheader("Ask the HR Agent")

question = st.text_input(
    "Enter your question",
    placeholder="How many annual leave days are allowed?"
)

with st.expander("Example Questions"):

    st.write("1. How many annual leave days are allowed?")
    st.write("2. Calculate 10 percent of 500000.")
    st.write(
        "3. According to the travel policy, calculate "
        "the reimbursement for travelling 120 km."
    )
    st.write("4. What is the annual training allowance?")
    st.write("5. How many days can employees work from home?")

if st.button("Run AI Agent", type="primary"):

    if not question.strip():
        st.warning("Please enter a question.")

    else:

        try:

            with st.spinner("Agent is processing your question..."):

                answer, history = run_agent(question)

            st.success("Agent execution completed")

            col1, col2 = st.columns(2)

            with col1:
                st.metric("Tools Executed", len(history))

            with col2:
                st.metric(
                    "Unique Tools Used",
                    len(set(item["tool"] for item in history))
                )

            st.subheader("Agent Response")
            st.markdown(answer)

            st.divider()

            st.subheader("Tool Execution History")

            if not history:
                st.info("No external tools were used.")

            for index, item in enumerate(history, start=1):

                with st.expander(
                    f"Step {index}: {item['tool']}",
                    expanded=True
                ):

                    st.write("**Tool Arguments**")
                    st.json(item["arguments"])

                    if item["tool"] == "search_documents":

                        st.write("**Retrieved Documents**")

                        for document in item["result"]:

                            st.markdown(
                                f"**Source:** {document['source']}"
                            )

                            st.text(document["content"])

                            st.caption(
                                f"Search score: {document['score']}"
                            )

                            st.divider()

                    else:

                        st.write("**Tool Result**")
                        st.json(item["result"])

        except Exception as error:

            st.error(f"Agent execution failed: {error}")

            st.info(
                "Ensure Ollama is running and "
                "llama3.2:3b is available."
            )
