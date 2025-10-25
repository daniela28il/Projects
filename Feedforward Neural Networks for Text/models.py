# models.py
import nltk
import torch
import torch.nn as nn
from nltk import pad_sequence
from torch import optim
import numpy as np
import random
from torch.nn.utils.rnn import pad_sequence
from torch.utils.data import DataLoader
from sentiment_data import *

class SentimentClassifier(object):
    """
    Sentiment classifier base type
    """

    def predict(self, ex_words: List[str], has_typos: bool) -> int:
        """
        Makes a prediction on the given sentence
        :param ex_words: words to predict on
        :param has_typos: True if we are evaluating on data that potentially has typos, False otherwise. If you do
        spelling correction, this parameter allows you to only use your method for the appropriate dev eval in Q3
        and not otherwise
        :return: 0 or 1 with the label
        """
        raise Exception("Don't call me, call my subclasses")

    def predict_all(self, all_ex_words: List[List[str]], has_typos: bool) -> List[int]:
        """
        You can leave this method with its default implementation, or you can override it to a batched version of
        prediction if you'd like. Since testing only happens once, this is less critical to optimize than training
        for the purposes of this assignment.
        :param all_ex_words: A list of all exs to do prediction on
        :param has_typos: True if we are evaluating on data that potentially has typos, False otherwise.
        :return:
        """
        return [self.predict(ex_words, has_typos) for ex_words in all_ex_words]


class TrivialSentimentClassifier(SentimentClassifier):
    def predict(self, ex_words: List[str], has_typos: bool) -> int:
        """
        :param ex:
        :return: 1, always predicts positive class
        """
        return 1


class NeuralSentimentClassifier(SentimentClassifier):
    """
    Implement your NeuralSentimentClassifier here. This should wrap an instance of the network with learned weights
    along with everything needed to run it on new data (word embeddings, etc.). You will need to implement the predict
    method and you can optionally override predict_all if you want to use batching at inference time (not necessary,
    but may make things faster!)
    """
    def __init__(self, model, word_embeddings):
        self.model = model
        self.word_embeddings = word_embeddings

    def get_closest_word(self, word, vocab):
        min_distance = float('inf')

        closest_word = None

        for vocab_word in vocab:

            distance = nltk.edit_distance(word, vocab_word)

            if distance < min_distance:
                min_distance = distance

                closest_word = vocab_word

        return closest_word

    def predict(self, ex_words: List[str], has_typos: bool) -> int:
        vocab = self.word_embeddings.word_indexer
        encoded_sentence = []

        for word in ex_words:

            word_idx = vocab.index_of(word)

            if word_idx == -1:

                if has_typos:

                    corrected_word = self.get_closest_word(word, vocab)

                    word_idx = vocab.index_of(corrected_word) if corrected_word else vocab.index_of("UNK")

                else:

                    word_idx = vocab.index_of("UNK")

            encoded_sentence.append(word_idx)

        encoded_sentence = torch.tensor(encoded_sentence, dtype=torch.long).unsqueeze(0)

        with torch.no_grad():
            log_probs = self.model(encoded_sentence)
            prediction = torch.argmax(log_probs, dim=1).item()

        return prediction

    def predict_all(self, all_ex_words: List[List[str]], has_typos: bool) -> List[int]:
        vocab = self.word_embeddings.word_indexer
        sentences = [
            torch.tensor([vocab.index_of(word) if vocab.index_of(word) != -1 else vocab.index_of("UNK") for word in ex], dtype=torch.long)
            for ex in all_ex_words
        ]
        padded_sentences = pad_sequence(sentences, batch_first=True, padding_value=0)

        with torch.no_grad():
            log_probs = self.model(padded_sentences)
            predictions = torch.argmax(log_probs, dim=1).tolist()

        return predictions

def train_deep_averaging_network(args, train_exs: List[SentimentExample], dev_exs: List[SentimentExample],
                                 word_embeddings: WordEmbeddings, train_model_for_typo_setting: bool) -> NeuralSentimentClassifier:
    """
    :param args: Command-line args so you can access them here
    :param train_exs: training examples
    :param dev_exs: development set, in case you wish to evaluate your model during training
    :param word_embeddings: set of loaded word embeddings
    :param train_model_for_typo_setting: True if we should train the model for the typo setting, False otherwise
    :return: A trained NeuralSentimentClassifier model. Note: you can create an additional subclass of SentimentClassifier
    and return an instance of that for the typo setting if you want; you're allowed to return two different model types
    for the two settings.
    """
    input_size = word_embeddings.get_embedding_length()
    hidden_size = args.hidden_size
    output_size = 2
    batch_size = args.batch_size

    vocab = word_embeddings.word_indexer
    pad_idx = 0

    def encode_sentence(sentence):
        return torch.tensor([vocab.index_of(word) if vocab.index_of(word) != -1 else vocab.index_of("UNK") for word in sentence], dtype=torch.long)

    train_data = [(encode_sentence(ex.words), ex.label) for ex in train_exs]
    dev_data = [(encode_sentence(ex.words), ex.label) for ex in dev_exs]


    def collate_fn(batch):
        sentences, labels = zip(*batch)
        padded_sentences = pad_sequence(sentences, padding_value=0)  # Remove batch_first argument
        padded_sentences = padded_sentences.transpose(0, 1)  # Convert to batch-first format manually

        labels = torch.tensor(labels, dtype=torch.long)
        return padded_sentences, labels

    train_loader = DataLoader(train_data, batch_size=batch_size, shuffle=True,
                              collate_fn=collate_fn, pin_memory=True)
    dev_loader = DataLoader(dev_data, batch_size=batch_size, shuffle=False,
                            collate_fn=collate_fn, pin_memory=True)

    # Check if GPU is available
    device = torch.device("cuda" if torch.cuda.is_available() else "cpu")

    # Move the model to GPU if available
    model = DeepAveragingNetwork(len(vocab), input_size, hidden_size, output_size, word_embeddings.vectors).to(device)

    optimizer = optim.Adam(model.parameters(), lr=args.lr)
    loss_fn = nn.NLLLoss()

    for epoch in range(args.num_epochs):
        model.train()
        total_loss = 0
        for batch_sentences, batch_labels in train_loader:
            # Move data to the same device (GPU or CPU)
            batch_sentences, batch_labels = batch_sentences.to(device), batch_labels.to(device)

            optimizer.zero_grad()
            log_probs = model(batch_sentences)  # Forward pass
            loss = loss_fn(log_probs, batch_labels)  # Calculate loss
            loss.backward()  # Backpropagate
            optimizer.step()  # Update parameters

            total_loss += loss.item()

        print(f"Epoch {epoch + 1}/{args.num_epochs}, Loss: {total_loss:.4f}")

    return NeuralSentimentClassifier(model, word_embeddings)

class DeepAveragingNetwork(nn.Module):
    def __init__(self, vocab_size, embed_dim, hidden_size, output_size, pretrained_embeddings):
        super(DeepAveragingNetwork, self).__init__()

        self.embedding = nn.Embedding.from_pretrained(torch.FloatTensor(pretrained_embeddings), freeze=False, padding_idx=0)
        self.fc1 = nn.Linear(embed_dim, hidden_size)
        self.relu = nn.ReLU()
        self.dropout = nn.Dropout(0.3)
        self.fc2 = nn.Linear(hidden_size, output_size)
        self.log_softmax = nn.LogSoftmax(dim=1)

        nn.init.xavier_uniform_(self.fc1.weight)
        nn.init.xavier_uniform_(self.fc2.weight)

    def forward(self, x):
        embedded = self.embedding(x)
        avg_embedding = embedded.mean(dim=1)
        hidden = self.dropout(self.relu(self.fc1(avg_embedding)))
        output = self.log_softmax(self.fc2(hidden))
        return output