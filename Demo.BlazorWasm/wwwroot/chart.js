// Draws one function's output with TradingView's Lightweight Charts (window.LightweightCharts).
const charts = new WeakMap();
const css = name => getComputedStyle(document.documentElement).getPropertyValue(name).trim();

export function render(host, spec) {
    const lib = window.LightweightCharts;
    if (!lib) {
        host.innerHTML = '<p class="chart-missing">The chart library could not be loaded. The latest values are listed below.</p>';
        return;
    }

    let state = charts.get(host);
    if (state?.key !== spec.key) {
        dispose(host);
        state = create(lib, host, spec);
        charts.set(host, state);
    }

    const at = (values, i) => i >= spec.begIdx ? values[i - spec.begIdx] ?? null : null;
    state.candles.setData(spec.bars);
    state.columns = spec.series.map(s => spec.bars.map((_, i) => at(s.values, i)));
    state.bars = spec.bars;

    if (spec.pattern) {
        const hits = state.columns[0].map((value, i) => ({ value, i })).filter(h => h.value);
        state.markers.setMarkers(hits.map(({ value, i }) => ({
            time: spec.bars[i].time,
            position: value > 0 ? 'belowBar' : 'aboveBar',
            shape: value > 0 ? 'arrowUp' : 'arrowDown',
            color: css('--chart-1'),
            text: hits.length > 12 ? '' : String(value),
        })));
    } else {
        const digits = precision(state.columns.flat());
        state.lines.forEach((line, n) => {
            line.applyOptions({ priceFormat: { type: 'price', precision: digits, minMove: 10 ** -digits } });
            line.setData(spec.bars.map((bar, i) => state.columns[n][i] === null
                ? { time: bar.time }
                : {
                    time: bar.time, value: state.columns[n][i],
                    ...(spec.series[n].histogram && { color: css(state.columns[n][i] < 0 ? '--chart-down' : '--chart-up') }),
                }));
        });
        state.digits = digits;
        // Nearer the left edge the label would be cut off, and the start is plain to see.
        const first = spec.bars[spec.begIdx];
        state.markers.setMarkers(spec.begIdx > spec.bars.length / 16 && first && spec.series[0].values.length
            ? [{ time: first.time, position: 'aboveBar', shape: 'circle', size: 0.6, color: css('--chart-1'), text: `BegIdx ${spec.begIdx}` }]
            : []);
    }

    if (!state.framed) {
        state.chart.timeScale().fitContent();
        state.framed = true;
    }

    legend(state, spec.bars.length - 1);
}

export function dispose(host) {
    charts.get(host)?.chart.remove();
    charts.delete(host);
    host.replaceChildren();
}

// The outer Bollinger bands are one envelope; a histogram is coloured by sign.
function tone({ name, histogram }, n) {
    return name === 'RealLowerBand' ? '--chart-1' : histogram ? '--chart-text' : `--chart-${n + 1}`;
}

function precision(values) {
    const top = Math.max(...values.filter(v => v !== null).map(Math.abs), 0);
    return top >= 1000 ? 0 : top >= 10 ? 2 : top >= 0.5 ? 3 : 5;
}

function create(lib, host, spec) {
    const chart = lib.createChart(host, {
        autoSize: true,
        layout: {
            background: { color: 'transparent' },
            textColor: css('--chart-text'),
            fontFamily: getComputedStyle(document.body).fontFamily,
            fontSize: 12,
            panes: { separatorColor: css('--chart-line'), enableResize: false },
        },
        grid: { vertLines: { color: css('--chart-grid') }, horzLines: { color: css('--chart-grid') } },
        rightPriceScale: { borderColor: css('--chart-line') },
        timeScale: { borderColor: css('--chart-line'), rightOffset: 2 },
        crosshair: { mode: lib.CrosshairMode.Normal },
        // The wheel scrolls the page; drag, pinch and the axes move the chart.
        handleScroll: { mouseWheel: false, vertTouchDrag: false },
        handleScale: { mouseWheel: false },
        localization: { locale: 'en-GB', dateFormat: 'yyyy-MM-dd' },
    });

    const up = css('--chart-up');
    const down = css('--chart-down');
    const candles = chart.addSeries(lib.CandlestickSeries, {
        upColor: up, downColor: down, borderUpColor: up, borderDownColor: down, wickUpColor: up, wickDownColor: down,
        priceLineVisible: false,
    });

    const own = !spec.pattern && !spec.overlay;
    const lines = spec.pattern ? [] : spec.series.map((s, n) => chart.addSeries(
        s.histogram ? lib.HistogramSeries : lib.LineSeries,
        {
            color: css(tone(s, n)), lineWidth: 2, priceLineVisible: false,
            ...(s.dots && { lineVisible: false, pointMarkersVisible: true, pointMarkersRadius: 1.5 }),
        },
        own ? 1 : 0));

    if (own) {
        spec.guides.forEach(price => lines[0].createPriceLine({
            price, color: css('--chart-text'), lineWidth: 1, lineStyle: lib.LineStyle.Dashed, axisLabelVisible: false,
        }));
        chart.panes()[0].setStretchFactor(3);
        chart.panes()[1].setStretchFactor(2);
    }

    const state = {
        key: spec.key, chart, candles, lines, own, source: spec.source, series: spec.series,
        markers: lib.createSeriesMarkers(spec.pattern ? candles : lines[0], []), pattern: spec.pattern,
        legends: [0, 1].slice(0, own ? 2 : 1).map(() => host.appendChild(Object.assign(document.createElement('div'), { className: 'chart-legend' }))),
    };
    // The panes get their heights after the first layout, and new ones on every resize.
    chart.timeScale().subscribeSizeChange(() => requestAnimationFrame(() => charts.get(host) === state && place(state)));
    chart.subscribeCrosshairMove(e => legend(state, e.logical ?? state.bars.length - 1));
    return state;
}

// The values under the crosshair, or the last bar's when the pointer is elsewhere.
function legend(state, index) {
    const bar = state.bars[index];
    if (!bar) {
        return;
    }

    const price = v => v.toFixed(2);
    const values = state.series.map((s, n) => {
        const value = state.columns[n][index];
        const text = value === null ? 'no value' : state.pattern ? value : value.toFixed(state.digits);
        return `<span><i style="background:var(${tone(s, n)})"></i>${s.name} <b>${text}</b></span>`;
    }).join('');
    const ohlc = `<span><b>${state.source}</b> ${bar.time}</span>`
        + ['open', 'high', 'low', 'close'].map(k => `<span class="ohlc">${k[0].toUpperCase()} <b>${price(bar[k])}</b></span>`).join('');

    state.legends[0].innerHTML = state.own ? ohlc : ohlc + values;
    if (state.own) {
        state.legends[1].innerHTML = values;
        place(state);
    }
}

function place(state) {
    if (state.own) {
        state.legends[1].style.top = `${state.chart.paneSize(0).height + 9}px`;
    }
}
