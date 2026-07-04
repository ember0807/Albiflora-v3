import React from 'react';

const AiCard = ({ title, children, className }) => (
    <div className={`ai-card ${className}`}>
        <h3 className="ai-card-title">{title}</h3>
        <div className="ai-card-body">{children}</div>
    </div>
);

export default AiCard;