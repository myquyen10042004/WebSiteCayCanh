document.getElementById("chatbot-toggle").onclick = () => {
    document.getElementById("chatbot-box").style.display = "block";
};

function closeChatbot() {
    document.getElementById("chatbot-box").style.display = "none";
}

function sendChat() {
    let input = document.getElementById("chatbot-text");
    let msg = input.value.trim();
    if (!msg) return;

    addMessage("Bạn", msg);
    input.value = "";

    fetch("/Customer/ChatBot/Ask", {
        method: "POST",
        headers: { "Content-Type": "application/x-www-form-urlencoded" },
        body: "question=" + encodeURIComponent(msg)
    })
        .then(res => res.json())
        .then(data => {
            addMessage("Bot", data.reply);
        });
}

function addMessage(sender, text) {
    let box = document.getElementById("chatbot-messages");
    box.innerHTML += `<p><b>${sender}:</b><br/>${text.replace(/\n/g, "<br/>")}</p>`;
    box.scrollTop = box.scrollHeight;
}
