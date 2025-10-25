# models.py

import numpy as np
import torch
import torch.nn as nn
import torch.nn.functional as F

from transformer import PositionalEncoding


class LanguageModel(object):

    def get_next_char_log_probs(self, context) -> np.ndarray:
        """
        Returns a log probability distribution over the next characters given a context.
        The log should be base e

        NOTE: You should make sure you call model.eval() to determinize inference here (turns off dropout
        layers in TransformerEncoder).
        :param context: the string context that the LM conditions on
        :return: A numpy vector log P(y | context) where y ranges over the output vocabulary.
        """
        raise Exception("Only implemented in subclasses")


    def get_log_prob_sequence(self, next_chars, context) -> float:
        """
        Scores a bunch of characters following context. That is, returns
        log P(nc1, nc2, nc3, ... | context) = log P(nc1 | context) + log P(nc2 | context, nc1), ...
        The log should be base e

        NOTE: You should make sure you call model.eval() to determinize inference here (turns off dropout
        layers in TransformerEncoder).
        :param next_chars:
        :param context:
        :return: The float probability
        """
        raise Exception("Only implemented in subclasses")

class LMTransformer(nn.Module):
    def __init__(self, vocab_size, d_model, num_heads, num_layers, max_len):
        super().__init__()
        self.embedding = nn.Embedding(vocab_size, d_model)
        self.positional_encoding = PositionalEncoding(d_model, num_positions=max_len)
        encoder_layer = nn.TransformerEncoderLayer(d_model, num_heads, dim_feedforward=2*d_model)
        self.encoder = nn.TransformerEncoder(encoder_layer, num_layers)
        self.output = nn.Linear(d_model, vocab_size)

    def forward(self, x, src_mask=None):
        """
        :param x: (batch_size, seq_len)
        :param src_mask: attention mask (seq_len, seq_len)
        """
        x = self.embedding(x)
        x = self.positional_encoding(None, x)
        x = x.transpose(0, 1)
        x = self.encoder(x, mask=src_mask)
        x = x.transpose(0, 1)
        return F.log_softmax(self.output(x), dim=-1)

def generate_causal_mask(size):
    mask = torch.triu(torch.ones(size, size), diagonal=1).bool()
    return mask.masked_fill(mask, float('-inf'))

class UniformLanguageModel(LanguageModel):
    def __init__(self, voc_size):
        self.voc_size = voc_size

    def get_next_char_log_probs(self, context):
        return np.ones([self.voc_size]) * np.log(1.0/self.voc_size)

    def get_log_prob_sequence(self, next_chars, context):
        return np.log(1.0/self.voc_size) * len(next_chars)


class NeuralLanguageModel(LanguageModel):
    def __init__(self, model, vocab_index):
        self.model = model
        self.vocab_index = vocab_index
        self.model.eval()

    def get_next_char_log_probs(self, context):
        context_idx = [self.vocab_index.index_of(c) for c in context[-50:]]
        if len(context_idx) == 0:
            return np.ones(len(self.vocab_index)) * np.log(1.0 / len(self.vocab_index))
        x = torch.LongTensor([context_idx])
        mask = generate_causal_mask(len(context_idx))
        with torch.no_grad():
            log_probs = self.model(x, mask)
        return log_probs[0, -1].cpu().numpy()

    def get_log_prob_sequence(self, next_chars, context):
        log_prob = 0.0
        for c in next_chars:
            probs = self.get_next_char_log_probs(context)
            log_prob += probs[self.vocab_index.index_of(c)]
            context += c
        return log_prob


def train_lm(args, train_text, dev_text, vocab_index):
    vocab_size = len(vocab_index)
    d_model = 128
    num_heads = 4
    num_layers = 2
    max_len = 50
    batch_size = 64
    num_epochs = 10
    lr = 1e-3

    model = LMTransformer(vocab_size, d_model, num_heads, num_layers, max_len)
    model.train()
    optimizer = torch.optim.Adam(model.parameters(), lr=lr)
    loss_fcn = nn.NLLLoss()

    def make_batches(text, seq_len, batch_size):
        inputs = []
        targets = []
        for i in range(0, len(text) - seq_len):
            input_seq = [vocab_index.index_of(c) for c in text[i:i + seq_len]]
            target_seq = [vocab_index.index_of(c) for c in text[i + 1:i + seq_len + 1]]
            inputs.append(input_seq)
            targets.append(target_seq)
        inputs = torch.LongTensor(inputs)
        targets = torch.LongTensor(targets)
        return torch.utils.data.DataLoader(list(zip(inputs, targets)), batch_size=batch_size, shuffle=True)

    train_loader = make_batches(train_text, max_len, batch_size)

    for epoch in range(num_epochs):
        total_loss = 0.0
        for x, y in train_loader:
            optimizer.zero_grad()
            mask = generate_causal_mask(x.size(1))
            log_probs = model(x, mask)
            loss = loss_fcn(log_probs.view(-1, vocab_size), y.view(-1))
            loss.backward()
            optimizer.step()
            total_loss += loss.item()
        print(f"Epoch {epoch + 1}, Loss: {total_loss / len(train_loader)}")

    model.eval()
    return NeuralLanguageModel(model, vocab_index)
  