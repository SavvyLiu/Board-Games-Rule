USE master;
GO

DROP DATABASE IF EXISTS bgr_main;

CREATE DATABASE bgr_main;

USE bgr_main;
GO

CREATE TABLE Games (
	GameID INT IDENTITY(1,1) PRIMARY KEY,
	Title VARCHAR(64) UNIQUE NOT NULL,
	ImagePath VARCHAR(64) NOT NULL,
	RulebookUrl VARCHAR(256) NOT NULL
)

CREATE TABLE Questions (
	QuestionID INT IDENTITY (1,1) PRIMARY KEY,
	GameID INT NOT NULL REFERENCES Games(GameID) ON DELETE CASCADE,
	Username VARCHAR(32) NOT NULL,
	Header VARCHAR(256) NOT NULL,
	Body VARCHAR(2048) NOT NULL,
	UpvoteCount INT NOT NULL,
	
)

CREATE TABLE Answers (
	AnswerID INT IDENTITY(1, 1) PRIMARY KEY,
	QuestionID INT NOT NULL REFERENCES Questions(QuestionID) ON DELETE CASCADE,
	Username VARCHAR(32) NOT NULL,
	Content VARCHAR(4096) NOT NULL,
	UpvoteCount INT NOT NULL
)

CREATE TABLE Ratings (
	RatingID INT IDENTITY(1, 1) PRIMARY KEY,
	GameID INT NOT NULL REFERENCES Games(GameID) ON DELETE CASCADE,
	Grade TINYINT NOT NULL,
	Comment VARCHAR(2048) NOT NULL,
	CONSTRAINT Grade CHECK (Grade >= 1 AND Grade <= 5)
)

INSERT INTO Games (Title, ImagePath, RulebookUrl) VALUES
	('Catan', 'images/catan-logo.jpg', 'https://www.catan.com/sites/default/files/2021-06/catan_base_rules_2020_200707.pdf'),
	('Trio', 'images/trio-logo.jpg', 'https://board-game-rules.com/wp-content/uploads/2025/01/trio_Official-Rules.pdf'),
	('Uno', 'images/uno-logo.jpg', 'https://service.mattel.com/instruction_sheets/W2085-Eng.pdf'),
	('Wingspan', 'images/wingspan-logo.jpg', 'https://board-game-rules.com/wp-content/uploads/2025/01/wingspan_Official-Rules.pdf')


INSERT INTO Questions(GameID, Username, Header, Body, UpvoteCount) VALUES 
	(3, 'Alex R.', 'Can I play a wild card on another wild card?', 'A wild includes both the standard and wild draw four per the rules.', 8),
	(3, 'Emily A.', 'Can I stack a draw two on another draw two?', 'I''ve heard you can but idk. Please lmk.', 4)

INSERT INTO Answers(QuestionID, Username, Content, UpvoteCount) VALUES
	(2, 'Jamie K.', 'House rule: Our group lets the next player stack another Draw Two if everyone agrees before the game.', 10),
	(2, 'Morgan T.', 'The next player draws two cards and loses their turn, so they can''t stack another Draw Two in response. https://service.mattel.com/instruction_sheets/W2085-Eng.pdf#page=2', 15)

INSERT INTO Ratings(GameID, Grade, Comment) VALUES
	(3, 5, 'Love it! My young children are always eager to play!'),
	(3, 3, 'Meh. Too simple for my group though I''ve heard others enjoy it')
